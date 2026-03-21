using PracticaReglasDeNegocio.DTOs.PedidoDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada
{
    public interface ICrearPedidoPuertoDeEntrada
    {
        Task Manejar(CrearPedidoSolicitudDTO solicitudCrearPedido);
    }
}
