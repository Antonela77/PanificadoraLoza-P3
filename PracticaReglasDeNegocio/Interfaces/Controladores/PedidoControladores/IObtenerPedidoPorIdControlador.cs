using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores
{
    public interface IObtenerPedidoPorIdControlador
    {
        Task<ObtenerPedidoPorIdEnvoltorio> ObtenerPedidoPorId(int IdPedido);
    }
}
