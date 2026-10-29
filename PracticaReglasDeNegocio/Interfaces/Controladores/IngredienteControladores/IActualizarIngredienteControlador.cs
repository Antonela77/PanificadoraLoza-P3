using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.IngredienteControladores
{
    public interface IActualizarIngredienteControlador
    {
        Task<ActualizarIngredienteEnvoltorio> ActualizarIngrediente(ActualizarIngredienteSolicitudDTO solicitud);
    }
}