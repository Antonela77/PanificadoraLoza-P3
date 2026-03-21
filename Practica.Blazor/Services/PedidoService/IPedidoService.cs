using Practica.Blazor.ViewModels.PedidoViewModels;
using PracticaReglasDeNegocio.DTOs.PedidoDTOs;

namespace Practica.Blazor.Services.PedidoService
{
    public interface IPedidoService
    {
        // lo que hace es definir los metodos q se van a implementar en el servicio de pedido
        Task<List<PedidoRespuestaViewModel>> ObtenerTodosAsync();
        // tarea asincrona que devuelve una lista de PedidoRespuestaViewModel con el metodo ObtenerTodosAsync
     
        Task<PedidoRespuestaViewModel> ObtenerPorIdAsync(int idPedido);
        //devuelve un PedidoRespuestaViewModel con el metodo ObtenerPorIdAsync que recibe un idPedido como parametro
        
        // Recibe el DTO de solicitud para la creación.
        Task CrearAsync(CrearPedidoSolicitudDTO pedido);
        // tarea asincrona que no devuelve nada y recibe un CrearPedidoSolicitudDTO como parametro
        
        // Recibe el ID y el DTO de solicitud para la actualización.
        Task ActualizarAsync(int id, ActualizarPedidoSolicitud pedido);
        //recibe un id y un ActualizarPedidoSolicitudDTO como parametros con los datos de pedido
        
        Task EliminarAsync(int id);
        // recibe un id como parametro para eliminar el pedido
        Task<DetallePedidoViewModel> ObtenerDetalleCompletoAsync(int idPedido);
    }
}
