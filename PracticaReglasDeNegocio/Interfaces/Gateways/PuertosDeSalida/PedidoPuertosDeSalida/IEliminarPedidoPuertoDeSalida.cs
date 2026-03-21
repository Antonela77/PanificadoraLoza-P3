using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida
{
    public interface IEliminarPedidoPuertoDeSalida
    {
        EliminarPedidoEnvoltorio PedidoEliminado { get; } // propiedad que devuelve el envoltorio con la respuesta del caso de uso
        Task Manejar(EliminarPedidoEnvoltorio eliminarPedidoEnvoltorio);
        // maneja la respuesta o salida después de eliminar un pedido 
    }
}
