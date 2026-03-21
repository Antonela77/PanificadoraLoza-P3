using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores
{
    public interface IActualizarPedidoControlador
    {
        Task<ActualizarPedidoEnvoltorio> ActualizarPedido(ActualizarPedidoSolicitud actualizarPedidoSolicitud);
        //define un método asíncrono (task) que recibe un actualizarPedidoSolicitud con los datos del pedido y devuelve un envoltorio con la respuesta
        //ActualizarPedido metodo que se va a encargar de actualizar el pedido
    }
}
