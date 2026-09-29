using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.TipoProductoCasosDeUso
{
    public class ObtenerTipoProductoPorIdCasoDeUso : IObtenerTipoProductoPorIdPuertoDeEntrada
    {
        readonly IObtenerTipoProductoPorIdPuertoDeSalida _presentador;
        readonly ITipoProductoRepositorio _obtenerporidrepositorio;

        public ObtenerTipoProductoPorIdCasoDeUso(ITipoProductoRepositorio obtenerporidrepositorio, IObtenerTipoProductoPorIdPuertoDeSalida presentador)
        {
            _presentador = presentador;
            _obtenerporidrepositorio = obtenerporidrepositorio;
        }
        public async Task Manejar(int idTipoProducto)
        {

            var tipoProductoRespuesta = new ObtenerTipoProductoPorIdEnvoltorio(); //crea un objeto que va a contener la respuesta

            var tipoProducto = await _obtenerporidrepositorio.ObtenerTipoProductoPorId(idTipoProducto); //llama al repositorio 


            if (tipoProducto == null)
            {
                tipoProductoRespuesta.ErroresValidacion.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdProducto",
                    ErrorMessage = "El tipo de producto  ingresado no existe o fue eliminado"

                });

                await _presentador.Manejar(tipoProductoRespuesta);
                return;
            }
            //tipoProductoRespuesta.TipoProducto = new TipoProductoRespuestaDTO
            //{
            //    IdTipoProducto = tipoProducto.Id,
            //    TipoProd = tipoProducto.Tipo,


            //};
            tipoProductoRespuesta.TipoProducto = new TipoProductoRespuestaDTO(
                tipoProducto.Id,
                tipoProducto.Tipo,
                tipoProducto.Descripcion
                );
            await _presentador.Manejar(tipoProductoRespuesta); //llama al presentador para que maneje la respuesta, en este caso muestra los datos del tipo de producto obtenido
        }
    }
}