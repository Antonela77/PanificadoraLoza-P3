using Practica.Entidades.Entidades;
using Practica.Validaciones;
using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.TipoProductoCasosDeUso
{
    // Crea o edita un producto junto con todas sus unidades de venta en UN solo guardado:
    // si algo falla, no queda nada a medias.
    public class GuardarProductoCasoDeUso : IGuardarProductoPuertoDeEntrada
    {
        private readonly ITipoProductoRepositorio _tipoProductoRepositorio;
        private readonly IUnidadVentaRepositorio _unidadVentaRepositorio;
        private readonly IGuardarProductoPuertoDeSalida _presentador;

        public GuardarProductoCasoDeUso(
            ITipoProductoRepositorio tipoProductoRepositorio,
            IUnidadVentaRepositorio unidadVentaRepositorio,
            IGuardarProductoPuertoDeSalida presentador)
        {
            _tipoProductoRepositorio = tipoProductoRepositorio;
            _unidadVentaRepositorio = unidadVentaRepositorio;
            _presentador = presentador;
        }

        public async Task Manejar(GuardarProductoSolicitudDTO solicitud)
        {
            var respuesta = new GuardarProductoEnvoltorio();
            var errores = new List<ValidacionErrorDTO>();

            var nombre = (solicitud.Nombre ?? "").Trim().ToUpperInvariant();
            var unidades = solicitud.Unidades ?? new List<GuardarUnidadProductoDTO>();
            bool esNuevo = !solicitud.IdTipoProducto.HasValue || solicitud.IdTipoProducto.Value <= 0;

            // ── Validaciones de los datos recibidos ──
            try
            {
                Validador.Contra(nombre, "Tipo")
                    .NotNullOrEmpty()
                    .MinLength(3)
                    .MaxLength(50);
            }
            catch (Exception ex)
            {
                errores.Add(new ValidacionErrorDTO { PropertyName = "Producto", ErrorMessage = ex.Message });
            }

            if (unidades.Count == 0)
                errores.Add(new ValidacionErrorDTO { PropertyName = "Unidades", ErrorMessage = "El producto necesita al menos una unidad de venta." });

            if (unidades.Any(u => u.Precio <= 0))
                errores.Add(new ValidacionErrorDTO { PropertyName = "Precio", ErrorMessage = "El precio de cada unidad debe ser mayor a cero." });

            if (unidades.GroupBy(u => u.Unidad).Any(g => g.Count() > 1))
                errores.Add(new ValidacionErrorDTO { PropertyName = "Unidad", ErrorMessage = "El producto no puede tener la misma unidad de venta más de una vez." });

            if (errores.Count > 0)
            {
                await Responder(respuesta, errores);
                return;
            }

            // ── Nombre duplicado ──
            var todos = await _tipoProductoRepositorio.ObtenerTodosTipoProducto();
            bool nombreRepetido = todos.Any(p =>
                p.Tipo.Trim().ToUpperInvariant() == nombre &&
                (esNuevo || p.Id != solicitud.IdTipoProducto!.Value));

            if (nombreRepetido)
            {
                errores.Add(new ValidacionErrorDTO { PropertyName = "Producto", ErrorMessage = "Ya existe un producto con ese nombre." });
                await Responder(respuesta, errores);
                return;
            }

            var ahora = DateTime.Now;
            Producto producto;
            var existentes = new List<UnidadVenta>();

            if (esNuevo)
            {
                producto = new Producto
                {
                    Tipo = nombre,
                    FechaCreado = ahora,
                    FechaActualizado = ahora
                };

                var desc = solicitud.Descripcion?.Trim();
                producto.Descripcion = string.IsNullOrEmpty(desc) ? null : desc;
            }
            else
            {
                var encontrado = await _tipoProductoRepositorio.ObtenerTipoProductoPorId(solicitud.IdTipoProducto!.Value);
                if (encontrado == null)
                {
                    errores.Add(new ValidacionErrorDTO { PropertyName = "IdTipoProducto", ErrorMessage = "El producto no existe o fue eliminado." });
                    await Responder(respuesta, errores);
                    return;
                }
                producto = encontrado;

                existentes = await _unidadVentaRepositorio.ObtenerPorTipoProducto(producto.Id);

                // las unidades con id tienen que ser de este producto y no pueden cambiar de tipo
                foreach (var u in unidades.Where(u => u.IdUnidadVenta > 0))
                {
                    var actual = existentes.FirstOrDefault(e => e.Id == u.IdUnidadVenta);
                    if (actual == null)
                        errores.Add(new ValidacionErrorDTO { PropertyName = "IdUnidadVenta", ErrorMessage = "Una de las unidades no existe o fue eliminada." });
                    else if (actual.Unidad != u.Unidad)
                        errores.Add(new ValidacionErrorDTO { PropertyName = "Unidad", ErrorMessage = "No se puede cambiar el tipo de una unidad ya cargada." });
                }

                if (errores.Count > 0)
                {
                    await Responder(respuesta, errores);
                    return;
                }
            }

            // ── Todo validado: recién ahora se modifica ──
            if (esNuevo)
            {
                await _tipoProductoRepositorio.CrearTipoProducto(producto);
            }
            else
            {
                producto.Tipo = nombre;

                // descripción: null = no se toca; vacía = se borra
                if (solicitud.Descripcion != null)
                {
                    var desc = solicitud.Descripcion.Trim();
                    producto.Descripcion = string.IsNullOrEmpty(desc) ? null : desc;
                }
                producto.FechaActualizado = ahora;

                // unidades quitadas
                var idsQueQuedan = unidades.Where(u => u.IdUnidadVenta > 0).Select(u => u.IdUnidadVenta).ToHashSet();
                foreach (var quitada in existentes.Where(e => !idsQueQuedan.Contains(e.Id)))
                {
                    quitada.Borrado = true;
                    quitada.FechaActualizado = ahora;
                }

                // precios modificados
                foreach (var u in unidades.Where(u => u.IdUnidadVenta > 0))
                {
                    var actual = existentes.First(e => e.Id == u.IdUnidadVenta);
                    if (actual.Precio != u.Precio)
                    {
                        actual.Precio = u.Precio;
                        actual.FechaActualizado = ahora;
                    }
                }
            }

            // unidades nuevas
            foreach (var u in unidades.Where(u => u.IdUnidadVenta <= 0))
            {
                await _unidadVentaRepositorio.CrearUnidadVenta(new UnidadVenta
                {
                    TipoProducto = producto,
                    Unidad = u.Unidad,
                    Precio = u.Precio,
                    FechaCreado = ahora,
                    FechaActualizado = ahora,
                    Borrado = false
                });
            }

            // un solo guardado para todo (ambos repositorios comparten el mismo contexto)
            await _tipoProductoRepositorio.GuardarCambios();

            respuesta.IdTipoProducto = producto.Id;
            respuesta.Mensaje = esNuevo ? "Producto creado correctamente." : "Producto actualizado correctamente.";
            await _presentador.Manejar(respuesta);
        }

        private async Task Responder(GuardarProductoEnvoltorio respuesta, List<ValidacionErrorDTO> errores)
        {
            respuesta.ErroresValidacion = errores;
            await _presentador.Manejar(respuesta);
        }
    }
}
