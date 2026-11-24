using Practica.Blazor.ViewModels.ReporteViewModels;

namespace Practica.Blazor.Services.ReporteService
{
    public interface IReporteService
    {
        Task<ReporteViewModel> ObtenerReporteAsync();
    }
}