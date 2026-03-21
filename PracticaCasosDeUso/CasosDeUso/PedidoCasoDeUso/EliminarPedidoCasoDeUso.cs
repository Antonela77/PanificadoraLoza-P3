using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.PedidoCasoDeUso
{
    public class EliminarPedidoCasoDeUso : IEliminarPedidoPuertoDeEntrada
    {
        readonly IEliminarPedidoPuertoDeSalida _presentador;
        readonly IPedidoRepositorio _eliminarpedidorepositorio;

        public EliminarPedidoCasoDeUso(IPedidoRepositorio eliminarpedidorepositorio, IEliminarPedidoPuertoDeSalida presentador)
        {
            _presentador = presentador; //inicializa _repositorio con el valor de repositorio
            _eliminarpedidorepositorio = eliminarpedidorepositorio;

        }
        public async Task Manejar(int idPedidoAEliminar)
        {
            var pedidoRespuesta = new EliminarPedidoEnvoltorio();

            if (idPedidoAEliminar <= 0)
            {
                pedidoRespuesta.Mensaje = "Id de pedido inválido";
                await _presentador.Manejar(pedidoRespuesta);
                return;

            }

            //busca el pedido por su id en la base de datos
            var pedido = await _eliminarpedidorepositorio.ObtenerPedidoPorId(idPedidoAEliminar); //llama al repositorio
            if (pedido == null) //si no existe devuelve null
            {
                pedidoRespuesta.Mensaje = "Pedido no encontrado, o ya ha sido eliminado";
                await _presentador.Manejar(pedidoRespuesta);
                return;
            }

            //si el pedido existe, procede a eliminarlo
            await _eliminarpedidorepositorio.BorrarPedido(pedido.Id);
            await _eliminarpedidorepositorio.GuardarCambios();

            pedidoRespuesta.IdPedido = pedido.Id; //asigna el id del pedido eliminado a la respuesta
            pedidoRespuesta.Mensaje = "Pedido eliminado correctamente";

            await _presentador.Manejar(pedidoRespuesta); //llama al presentador para que maneje la respuesta
        }
    }
}
