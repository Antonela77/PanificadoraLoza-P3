using Practica.Blazor.ViewModels.UnidadVentaViewModels;
using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;

namespace Practica.Blazor.Services.UnidadVentaService
{
    public interface IUnidadVentaService
    {
        Task<List<UnidadVentaRespuestaViewModel>> ObtenerPorTipoProductoAsync(int idTipoProducto);
        Task CrearAsync(CrearUnidadVentaDTO dto);
        Task ActualizarAsync(ActualizarUnidadVentaDTO dto);
        Task EliminarAsync(int idUnidadVenta);
    }
}