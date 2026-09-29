using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.IngredienteControladores
{
    public interface ICrearIngredienteControlador
    {
        Task<CrearIngredienteEnvoltorio> CrearIngrediente(CrearIngredienteSolicitudDTO solicitud);
    }
}