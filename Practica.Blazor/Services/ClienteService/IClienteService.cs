namespace Practica.Blazor.Services.ClienteService;

using Practica.Blazor.ViewModels.ClienteViewModels;
using PracticaReglasDeNegocio.DTOs.ClienteDTOs;

public interface IClienteService
    {

    // lo que hace es definir los metodos q se van a implementar en el servicio de cliente
    Task<List<ClienteRespuestaViewModel>> ObtenerTodosAsync();
    // tarea asincrona que devuelve una lista de ClienteRespuestaViewModel con el metodo ObtenerTodosAsync
    
    Task<ClienteRespuestaViewModel> ObtenerPorIdAsync(int idCliente);
    //devuelve un ClienteRespuestaViewModel con el metodo ObtenerPorIdAsync que recibe un idCliente como parametro
   
    // recibe el DTO de solicitud para la creación.
    //Task CrearAsync(CrearClienteSolicitudDTO cliente);
    //// tarea asincrona que no devuelve nada y recibe un CrearClienteSolicitudDTO como parametro
    Task<int?> CrearAsync(CrearClienteSolicitudDTO cliente); // ← Task<int?> en lugar de Task
    Task RestaurarAsync(int idCliente);                      // ← nueva
    // Recibe el ID y el DTO de solicitud para la actualización.
    Task ActualizarAsync(int id, ActualizarClienteSolicitud cliente);
    //recibe un id y un ActualizarClienteSolicitud como parametros con los datos de cliente
    
    Task EliminarAsync(int id);
    // recibe un id como parametro para eliminar el cliente

    Task<List<ClienteRespuestaViewModel>> ObtenerEliminadosAsync();
}

