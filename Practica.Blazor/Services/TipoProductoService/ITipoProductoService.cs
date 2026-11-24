using Practica.Blazor.ViewModels.TipoProductoViewModels;
using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;

namespace Practica.Blazor.Services.TipoProductoService
{
    public interface ITipoProductoService
    {
        // lo que hace es definir los metodos q se van a implementar en el servicio de tipoProducto
        Task<List<TipoProductoRespuestaViewModel>> ObtenerTodosAsync();
        // tarea asincrona que devuelve una lista de TipoProductoRespuestaViewModel con el metodo ObtenerTodosAsync

        Task<TipoProductoRespuestaViewModel> ObtenerPorIdAsync(int idTipoProducto);
        //devuelve un TipoProductoRespuestaViewModel con el metodo ObtenerPorIdAsync que recibe un idTipoProducto como parametro

        // Recibe el DTO de solicitud para la creación.
        Task CrearAsync(CrearTipoProductoSolicitudDTO tipoProducto);
        // tarea asincrona que no devuelve nada y recibe un CrearTipoProductoSolicitudDTO como parametro

        // Recibe el ID y el DTO de solicitud para la actualización.
        Task ActualizarAsync(int id, ActualizarTipoProductoSolicitud tipoProducto);
        //recibe un id y un ActualizarTipoProductoSolicitudDTO como parametros con los datos de tipoProducto

        Task EliminarAsync(int id);
        // recibe un id como parametro para eliminar el tipoProducto

        Task<int> GuardarProductoCompletoAsync(GuardarProductoSolicitudDTO solicitud);
    }
}
