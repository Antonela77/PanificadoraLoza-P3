using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores
{
    public interface IActualizarRecetaControlador
    {
        Task<ActualizarRecetaEnvoltorio> ActualizarReceta(ActualizarRecetaSolicitudDTO solicitud);
    }
}