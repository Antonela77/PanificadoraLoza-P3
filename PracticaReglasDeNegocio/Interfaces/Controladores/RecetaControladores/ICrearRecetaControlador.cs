using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores
{
    public interface ICrearRecetaControlador
    {
        Task<CrearRecetaEnvoltorio> CrearReceta(CrearRecetaSolicitudDTO solicitud);
    }
}