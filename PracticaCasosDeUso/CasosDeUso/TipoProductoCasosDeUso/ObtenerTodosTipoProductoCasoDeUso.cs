using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.TipoProductoCasosDeUso
{
    public class ObtenerTodosTipoProductoCasoDeUso : IObtenerTodosTipoProductoPuertoDeEntrada
    {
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

            var tipos = await _tipoProductoRepositorio.ObtenerTodosTipoProducto();

            if (tipos == null || tipos.Count == 0)
            {
                respuesta.TiposProductos = tipoProductoDTO;
                await _tipoProductoPresentador.Manejar(respuesta);
                return;
            }

            foreach (var tipo in tipos)
            {
                var cantidad = await _tipoProductoRepositorio.ContarUnidadesVentaPorTipoProducto(tipo.Id);

                var tipoRespuesta = new TipoProductoRespuestaDTO(
                    tipo.Id,
                    tipo.Tipo,
                    tipo.Descripcion,
                    cantidad
                );

                tipoProductoDTO.Add(tipoRespuesta);
            }

            respuesta.TiposProductos = tipoProductoDTO;
            await _tipoProductoPresentador.Manejar(respuesta);
        }
    }
}