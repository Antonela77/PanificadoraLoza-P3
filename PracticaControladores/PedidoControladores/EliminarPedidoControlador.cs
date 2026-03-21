using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;


namespace PracticaControladores.PedidoControladores
{
    public class EliminarPedidoControlador : IEliminarPedidoControlador
    {
        readonly IEliminarPedidoPuertoDeEntrada _eliminarPedidoPuertoDeEntrada;
        readonly IEliminarPedidoPuertoDeSalida _presentador;

        public EliminarPedidoControlador(IEliminarPedidoPuertoDeEntrada eliminarPedidoPuertoDeEntrada, IEliminarPedidoPuertoDeSalida presentador)
        {
            _eliminarPedidoPuertoDeEntrada = eliminarPedidoPuertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<EliminarPedidoEnvoltorio> EliminarPedido(int IdPedido)
        {
            await _eliminarPedidoPuertoDeEntrada.Manejar(IdPedido);
            return _presentador.PedidoEliminado;
        }
    }
}
