using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida
{
    public interface IActualizarPedidoPuertoDeSalida
    {
        ActualizarPedidoEnvoltorio PedidoActualizado { get; }
        Task Manejar(ActualizarPedidoEnvoltorio actualizarPedidoEnvoltorio);

        //este metodo se usa para manejar la salida o respuesta despues de actualizar la info de un pedido
        //recibe un objeto ActualizarPedidoEnvoltorio que contiene el Id del pedido actualizado y un mensaje
    }
}
