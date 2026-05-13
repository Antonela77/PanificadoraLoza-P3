using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.TipoProductoCasosDeUso
{
    public class ObtenerTodosTipoProductoCasoDeUso : IObtenerTodosTipoProductoPuertoDeEntrada
    {
        // declaro el repositorio que se va a usar para acceder a los clientes
        readonly ITipoProductoRepositorio _tipoProductoRepositorio;
        readonly IObtenerTodosTipoProductoPuertoDeSalida _tipoProductoPresentador;

        public ObtenerTodosTipoProductoCasoDeUso(ITipoProductoRepositorio tipoProductoRepositorio, IObtenerTodosTipoProductoPuertoDeSalida tipoProductoPresentador)
        {
            _tipoProductoRepositorio = tipoProductoRepositorio;
            _tipoProductoPresentador = tipoProductoPresentador;
        }

        public async Task Manejar()
        {

            var respuesta = new ObtenerTodosTipoProductoEnvoltorio();

            var tipoProductoDTO = new List<TipoProductoRespuestaDTO>();

            // traigo todos los tipo desde el repositorio
            var tipos = await _tipoProductoRepositorio.ObtenerTodosTipoProducto();

            // verifico si no hay clientes y devuelve una lista vacía
            if (tipos == null || tipos.Count == 0)
            {

                respuesta.TiposProductos = tipoProductoDTO;
                await _tipoProductoPresentador.Manejar(respuesta);
                return;
            }

            // copia cada tipo de la entidad a un DTO TipoProductoRespuestaDTO
            //foraeach para recorrer la lista de tipos de productos
            //foreach (var tipo in tipos)
            //{
            //    var tipoRespuesta = new TipoProductoRespuestaDTO();

            //    tipoRespuesta.IdTipoProducto = tipo.Id;
            //    tipoRespuesta.TipoProd = tipo.Tipo;

            //    tipoProductoDTO.Add(tipoRespuesta);
            //}
            foreach (var tipo in tipos)
            {
                var tipoRespuesta = new TipoProductoRespuestaDTO(
                    tipo.Id,
                    tipo.Tipo,
                    tipo.Descripcion
                );

                tipoProductoDTO.Add(tipoRespuesta);
            }

            // asigno la lista final de clientes transformados al envoltorio de respuesta
            respuesta.TiposProductos = tipoProductoDTO;

            await _tipoProductoPresentador.Manejar(respuesta);
        }
    }
}
