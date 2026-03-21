using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida
{
    public interface IObtenerTodosPedidoPuertoDeSalida
    {
        ObtenerTodosPedidoEnvoltorio PedidosObtenidos { get; }
        Task Manejar(ObtenerTodosPedidoEnvoltorio obtenerTodosPedidoEnvoltorio);
        //recibe una lista con los pedidos obtenidos
    }
}
