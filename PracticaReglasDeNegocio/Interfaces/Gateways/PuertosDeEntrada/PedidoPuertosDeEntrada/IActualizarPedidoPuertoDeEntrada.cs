using PracticaReglasDeNegocio.DTOs.PedidoDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada
{
    public interface IActualizarPedidoPuertoDeEntrada
    {
        Task Manejar(ActualizarPedidoSolicitud solicitudActualizarPedido);
    }
}
