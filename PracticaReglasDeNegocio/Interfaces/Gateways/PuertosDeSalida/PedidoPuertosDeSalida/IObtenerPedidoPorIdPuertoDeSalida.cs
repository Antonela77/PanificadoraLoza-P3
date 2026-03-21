using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida
{
    public interface IObtenerPedidoPorIdPuertoDeSalida
    {
        ObtenerPedidoPorIdEnvoltorio PedidoObtenido { get; }
        Task Manejar(ObtenerPedidoPorIdEnvoltorio obtenerPedidoPorIdEnvoltorio);
        //este puerto se usará para manejar la salida o respuesta después de recuperar la información de un pedido específico
        //el parametro obtenerPedidoPorIdEnvoltorio contiene los detalles del pedido recuperado
    }
}
