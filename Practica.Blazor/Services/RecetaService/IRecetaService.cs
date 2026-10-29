using Practica.Blazor.ViewModels.RecetaViewModels;
using PracticaReglasDeNegocio.DTOs.RecetaDTOs;

namespace Practica.Blazor.Services.RecetaService
{
    public interface IRecetaService
    {
        Task<List<RecetaRespuestaViewModel>> ObtenerTodasAsync();
        Task<RecetaRespuestaViewModel> ObtenerPorIdAsync(int idReceta);
        Task CrearAsync(CrearRecetaSolicitudDTO solicitud);
        Task ActualizarAsync(ActualizarRecetaSolicitudDTO solicitud);
        Task EliminarAsync(int idReceta);
    }
}