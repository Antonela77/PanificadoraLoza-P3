using PracticaReglasDeNegocio.DTOs.RecetaDTOs;

namespace Practica.Blazor.Services.IngredienteService
{
    public interface IIngredienteService
    {
        Task CrearAsync(CrearIngredienteSolicitudDTO solicitud);
        Task ActualizarAsync(ActualizarIngredienteSolicitudDTO solicitud);
        Task EliminarAsync(int idIngrediente);
    }
}