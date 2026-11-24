using Practica.Entidades.Entidades;
using Practica.Entidades.Enums;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.DTOs.VentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.VentaCasosDeUso
{
    // Edita una venta existente: conserva su número y queda marcada como editada (fecha y usuario).
    // Los productos que ya estaban conservan su precio; los nuevos toman el precio actual.
    public class EditarVentaCasoDeUso : IEditarVentaPuertoDeEntrada
    {
        private readonly IVentaRepositorio _repositorio;
        private readonly IEditarVentaPuertoDeSalida _presentador;

        public EditarVentaCasoDeUso(IVentaRepositorio repositorio, IEditarVentaPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(EditarVentaSolicitudDTO solicitud)
        {
            var respuesta = new EditarVentaEnvoltorio();
            var errores = new List<ValidacionErrorDTO>();

            if (solicitud.IdUsuario <= 0)
                errores.Add(new ValidacionErrorDTO { PropertyName = "IdUsuario", ErrorMessage = "No se pudo identificar al usuario." });

            if (solicitud.Detalles == null || solicitud.Detalles.Count == 0)
                errores.Add(new ValidacionErrorDTO { PropertyName = "Detalles", ErrorMessage = "La venta debe tener al menos un producto." });

            if (!Enum.IsDefined(typeof(MetodoPago), solicitud.MetodoPago))
                errores.Add(new ValidacionErrorDTO { PropertyName = "MetodoPago", ErrorMessage = "El método de pago no es válido." });

            if (!Enum.IsDefined(typeof(TipoEntrega), solicitud.TipoEntrega))
                errores.Add(new ValidacionErrorDTO { PropertyName = "TipoEntrega", ErrorMessage = "El tipo de entrega no es válido." });

            if (solicitud.Fecha.HasValue && solicitud.Fecha.Value > DateTime.Now.AddMinutes(5))
                errores.Add(new ValidacionErrorDTO { PropertyName = "Fecha", ErrorMessage = "La fecha de la venta no puede ser futura." });

            if (solicitud.Detalles != null && solicitud.Detalles.Any(d => d.Cantidad <= 0))
                errores.Add(new ValidacionErrorDTO { PropertyName = "Cantidad", ErrorMessage = "La cantidad de cada producto debe ser mayor a cero." });

            Venta? venta = null;
            if (errores.Count == 0)
            {
                venta = await _repositorio.ObtenerVentaPorId(solicitud.IdVenta);

                if (venta == null)
                    errores.Add(new ValidacionErrorDTO { PropertyName = "IdVenta", ErrorMessage = "La venta no existe." });
                else if (venta.Estado == EstadoVenta.Anulada)
                    errores.Add(new ValidacionErrorDTO { PropertyName = "IdVenta", ErrorMessage = "La venta está anulada: no se puede editar." });
            }

            if (errores.Count > 0 || venta == null)
            {
                respuesta.ErroresValidacion = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            // Cliente: opcional. Si no se elige ninguno, la venta va a "Consumidor final"
            int idCliente;
            if (solicitud.IdCliente.HasValue && solicitud.IdCliente.Value > 0)
            {
                if (!await _repositorio.ExisteCliente(solicitud.IdCliente.Value))
                {
                    errores.Add(new ValidacionErrorDTO { PropertyName = "IdCliente", ErrorMessage = "El cliente seleccionado no existe." });
                    respuesta.ErroresValidacion = errores;
                    await _presentador.Manejar(respuesta);
                    return;
                }
                idCliente = solicitud.IdCliente.Value;
            }
            else
            {
                var consumidorFinal = await _repositorio.ObtenerClienteConsumidorFinal();
                if (consumidorFinal == null)
                {
                    errores.Add(new ValidacionErrorDTO { PropertyName = "IdCliente", ErrorMessage = "No se encontró el cliente 'Consumidor final' (DNI 00000000)." });
                    respuesta.ErroresValidacion = errores;
                    await _presentador.Manejar(respuesta);
                    return;
                }
                idCliente = consumidorFinal.Id;
            }

            var ahora = DateTime.Now;

            // Productos pedidos, juntando las unidades repetidas
            var pedidos = solicitud.Detalles!
                .GroupBy(d => d.IdUnidadVenta)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Cantidad));

            var existentes = venta.Detalles.Where(d => !d.Borrado).ToList();

            // Primero se valida todo (productos nuevos que existan) y recién después se modifica
            var unidadesNuevas = new Dictionary<int, Practica.Entidades.Entidades.UnidadVenta>();
            foreach (var idUnidad in pedidos.Keys)
            {
                if (existentes.Any(d => d.IdUnidadVenta == idUnidad))
                    continue;

                var unidad = await _repositorio.ObtenerUnidadVentaPorId(idUnidad);
                if (unidad == null)
                {
                    errores.Add(new ValidacionErrorDTO { PropertyName = "IdUnidadVenta", ErrorMessage = "Uno de los productos no existe o fue eliminado." });
                    continue;
                }
                unidadesNuevas[idUnidad] = unidad;
            }

            if (errores.Count > 0)
            {
                respuesta.ErroresValidacion = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            // Datos generales
            venta.IdCliente = idCliente;
            venta.MetodoPago = solicitud.MetodoPago;
            venta.TipoEntrega = solicitud.TipoEntrega;
            if (solicitud.Fecha.HasValue)
                venta.Fecha = solicitud.Fecha.Value;

            // Productos que ya estaban: se actualiza la cantidad (mantienen su precio);
            // los que se sacaron se marcan como borrados
            foreach (var grupo in existentes.GroupBy(d => d.IdUnidadVenta))
            {
                var primero = grupo.First();

                if (pedidos.TryGetValue(grupo.Key, out var cantidad))
                {
                    primero.Cantidad = cantidad;
                    primero.ActualizadoPor = solicitud.IdUsuario;
                    primero.FechaActualizado = ahora;

                    // si por algún motivo había líneas repetidas, las sobrantes se descartan
                    foreach (var repetido in grupo.Skip(1))
                    {
                        repetido.Borrado = true;
                        repetido.ActualizadoPor = solicitud.IdUsuario;
                        repetido.FechaActualizado = ahora;
                    }
                }
                else
                {
                    foreach (var quitado in grupo)
                    {
                        quitado.Borrado = true;
                        quitado.ActualizadoPor = solicitud.IdUsuario;
                        quitado.FechaActualizado = ahora;
                    }
                }
            }

            // Productos nuevos: toman el precio actual
            foreach (var par in unidadesNuevas)
            {
                venta.Detalles.Add(new DetalleVenta
                {
                    IdUnidadVenta = par.Key,
                    Cantidad = pedidos[par.Key],
                    Precio = par.Value.Precio,
                    CreadoPor = solicitud.IdUsuario,
                    FechaCreado = ahora,
                    FechaActualizado = ahora
                });
            }

            // Marca de edición
            venta.FechaEdicion = ahora;
            venta.IdUsuarioEdicion = solicitud.IdUsuario;
            venta.ActualizadoPor = solicitud.IdUsuario;
            venta.FechaActualizado = ahora;

            await _repositorio.GuardarCambios();

            respuesta.IdVenta = venta.Id;
            respuesta.Mensaje = "Venta editada correctamente.";
            await _presentador.Manejar(respuesta);
        }
    }
}
