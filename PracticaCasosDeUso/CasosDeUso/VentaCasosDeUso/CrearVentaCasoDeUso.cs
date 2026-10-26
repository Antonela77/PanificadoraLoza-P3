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
    public class CrearVentaCasoDeUso : ICrearVentaPuertoDeEntrada
    {
        private readonly IVentaRepositorio _repositorio;
        private readonly ICrearVentaPuertoDeSalida _presentador;

        public CrearVentaCasoDeUso(IVentaRepositorio repositorio, ICrearVentaPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(CrearVentaSolicitudDTO solicitud)
        {
            var respuesta = new CrearVentaEnvoltorio();
            var errores = new List<ValidacionErrorDTO>();

            if (solicitud.IdUsuario <= 0)
                errores.Add(new ValidacionErrorDTO { PropertyName = "IdUsuario", ErrorMessage = "No se pudo identificar al vendedor." });

            if (solicitud.Detalles == null || solicitud.Detalles.Count == 0)
                errores.Add(new ValidacionErrorDTO { PropertyName = "Detalles", ErrorMessage = "Debe agregar al menos un producto." });

            if (errores.Count > 0)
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
            var detalles = new List<DetalleVenta>();

            foreach (var item in solicitud.Detalles!)
            {
                if (item.Cantidad <= 0)
                {
                    errores.Add(new ValidacionErrorDTO { PropertyName = "Cantidad", ErrorMessage = "La cantidad de cada producto debe ser mayor a cero." });
                    continue;
                }

                var unidad = await _repositorio.ObtenerUnidadVentaPorId(item.IdUnidadVenta);
                if (unidad == null)
                {
                    errores.Add(new ValidacionErrorDTO { PropertyName = "IdUnidadVenta", ErrorMessage = "Uno de los productos no existe o fue eliminado." });
                    continue;
                }

                detalles.Add(new DetalleVenta
                {
                    IdUnidadVenta = unidad.Id,
                    Cantidad = item.Cantidad,
                    Precio = unidad.Precio,   // precio congelado al momento de la venta
                    CreadoPor = solicitud.IdUsuario,
                    FechaCreado = ahora,
                    FechaActualizado = ahora
                });
            }

            if (errores.Count > 0)
            {
                respuesta.ErroresValidacion = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            var venta = new Venta
            {
                Fecha = ahora,
                IdCliente = idCliente,
                IdUsuario = solicitud.IdUsuario,
                Estado = EstadoVenta.Activa,
                CreadoPor = solicitud.IdUsuario,
                FechaCreado = ahora,
                FechaActualizado = ahora,
                Detalles = detalles
            };

            await _repositorio.CrearVenta(venta);
            await _repositorio.GuardarCambios();

            respuesta.IdVenta = venta.Id;
            respuesta.Total = detalles.Sum(d => d.Cantidad * d.Precio);
            respuesta.Mensaje = "Venta registrada correctamente.";
            await _presentador.Manejar(respuesta);
        }
    }
}
