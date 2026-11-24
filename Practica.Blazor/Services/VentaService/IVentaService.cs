using Practica.Blazor.ViewModels.VentaViewModels;
using PracticaReglasDeNegocio.DTOs.VentaDTOs;

namespace Practica.Blazor.Services.VentaService
{
    public interface IVentaService
    {
        Task<List<VentaRespuestaViewModel>> ObtenerTodasAsync();
        Task<VentaRespuestaViewModel> ObtenerPorIdAsync(int idVenta);

        // Devuelve el id de la venta creada
        Task<int> CrearAsync(CrearVentaSolicitudDTO solicitud);

        // No borra: anula la venta y deja registrado el motivo
        Task EliminarAsync(EliminarVentaSolicitudDTO solicitud);
        Task EditarAsync(EditarVentaSolicitudDTO solicitud);
    }
}
