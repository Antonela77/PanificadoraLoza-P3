using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.TipoProductoCasosDeUso
{
    public class EliminarTipoProductoCasoDeUso : IEliminarTipoProductoPuertoDeEntrada
    {
        readonly IEliminarTipoProductoPuertoDeSalida _presentador;
        readonly ITipoProductoRepositorio _eliminarTipoProductoRepositorio;

        public EliminarTipoProductoCasoDeUso(ITipoProductoRepositorio eliminarTipoProductoRepositorio, IEliminarTipoProductoPuertoDeSalida presentador)
        {
            _presentador = presentador; //inicializa _repositorio con el valor de repositorio
            _eliminarTipoProductoRepositorio = eliminarTipoProductoRepositorio;


        }
        public async Task Manejar(int idTipoProductoAEliminar)
        {
            var tipoProductoRespuesta = new EliminarTipoProductoEnvoltorio();

            if (idTipoProductoAEliminar <= 0)
            {
                tipoProductoRespuesta.Mensaje = "Id de tipo de producto inválido";
                await _presentador.Manejar(tipoProductoRespuesta);
                return;

            }

            //busca el tipo de producto por su id en la base de datos
            var tipoProducto = await _eliminarTipoProductoRepositorio.ObtenerTipoProductoPorId(idTipoProductoAEliminar); //llama al repositorio
            if (tipoProducto == null) //si no existe devuelve null
            {
                tipoProductoRespuesta.Mensaje = "Tipo de producto no encontrado, o ya ha sido eliminado";
                await _presentador.Manejar(tipoProductoRespuesta);
                return;
            }

            //si el tipo de producto existe, procede a eliminarlo
            await _eliminarTipoProductoRepositorio.BorrarTipoProducto(tipoProducto.Id);
            await _eliminarTipoProductoRepositorio.GuardarCambios();

            tipoProductoRespuesta.IdTipoProductoEliminado = tipoProducto.Id;
            tipoProductoRespuesta.Mensaje = "Tipo de producto eliminado correctamente";

            await _presentador.Manejar(tipoProductoRespuesta); //llama al presentador para que maneje la respuesta
        }
    }
}
