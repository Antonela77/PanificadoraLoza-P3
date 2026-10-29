using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores
{
    public interface IObtenerRecetaPorIdControlador
    {
        Task<ObtenerRecetaPorIdEnvoltorio> ObtenerRecetaPorId(int idReceta);
    }
}