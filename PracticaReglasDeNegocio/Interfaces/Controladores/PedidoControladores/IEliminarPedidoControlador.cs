using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores
{
    public interface IEliminarPedidoControlador
    {
        Task<EliminarPedidoEnvoltorio> EliminarPedido(int IdPedido);
    }
}
