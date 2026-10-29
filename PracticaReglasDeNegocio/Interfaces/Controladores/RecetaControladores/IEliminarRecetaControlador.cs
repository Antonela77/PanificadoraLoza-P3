using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores
{
    public interface IEliminarRecetaControlador
    {
        Task<EliminarRecetaEnvoltorio> EliminarReceta(int idReceta);
    }
}