using Practica.Validaciones;
using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.TipoProductoCasosDeUso
{
    public class ActualizarTipoProductoCasoDeUso : IActualizarTipoProductoPuertoDeEntrada
    {
        private readonly ITipoProductoRepositorio _tipoProductoRepositorio;
        private readonly IActualizarTipoProductoPuertoDeSalida _tipoProductoPresentador;


        public ActualizarTipoProductoCasoDeUso(ITipoProductoRepositorio tipoProductoRepositorio,
                                               IActualizarTipoProductoPuertoDeSalida tipoProductoPresentador)
        {
            _tipoProductoRepositorio = tipoProductoRepositorio;
            _tipoProductoPresentador = tipoProductoPresentador;
        }

        public async Task Manejar(ActualizarTipoProductoSolicitud tipoProductoDTO)
        {
            var errores = new List<ValidacionErrorDTO>();
            var respuesta = new ActualizarTipoProductoEnvoltorio();

            if (tipoProductoDTO.IdTipoProducto <= 0)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdProducto",
                    ErrorMessage = "El ID del tipo de producto es obligatorio y debe ser mayor que cero."
                });
                respuesta.Errores = errores;
                await _tipoProductoPresentador.Manejar(respuesta);
                return;
            }

            var tipoProductoExistente = await _tipoProductoRepositorio.ObtenerTipoProductoPorId(tipoProductoDTO.IdTipoProducto);
            if (tipoProductoExistente == null)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdProducto",
                    ErrorMessage = "El tipo de producto ingresado no existe."
                });
                respuesta.Errores = errores;
                await _tipoProductoPresentador.Manejar(respuesta);
                return;
            }

           
             try
             {
                if (!string.IsNullOrWhiteSpace(tipoProductoDTO.TipoProd))
                {
                    //normalización
                    var tipoNormalizado = tipoProductoDTO.TipoProd
                        .Trim()
                        .ToUpperInvariant();

                    //validación de duplicado
                    var lista = await _tipoProductoRepositorio.ObtenerTodosTipoProducto();

                    bool existe = lista.Any(p =>
                        p.Tipo == tipoNormalizado &&
                        p.Id != tipoProductoDTO.IdTipoProducto
                    );

                    if (existe)
                    {
                        errores.Add(new ValidacionErrorDTO
                        {
                            PropertyName = "Producto",
                            ErrorMessage = "Ya existe un producto con ese nombre."
                        });

                        respuesta.Errores = errores;
                        await _tipoProductoPresentador.Manejar(respuesta);
                        return;
                    }

                    //validar sobre el texto limpio
                    Validador.Contra(tipoNormalizado, "Tipo")
                        .MinLength(3)
                        .MaxLength(50);

                    // guardar el normalizado
                    tipoProductoExistente.Tipo = tipoNormalizado;
                }
            }
            catch (Exception ex)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Producto",
                    ErrorMessage = ex.Message
                });
                respuesta.Errores = errores;
                await _tipoProductoPresentador.Manejar(respuesta);
                return;
            }

            // descripción: null = no se toca; vacía = se borra
            if (tipoProductoDTO.Descripcion != null)
            {
                var descripcion = tipoProductoDTO.Descripcion.Trim();
                tipoProductoExistente.Descripcion = string.IsNullOrEmpty(descripcion) ? null : descripcion;
            }

            tipoProductoExistente.FechaActualizado = DateTime.Now;

            await _tipoProductoRepositorio.GuardarCambios();

            respuesta.IdTipoProducto = tipoProductoExistente.Id;
            respuesta.Mensaje = "Tipo de producto actualizado correctamente";
            await _tipoProductoPresentador.Manejar(respuesta);
        }
    }
}
