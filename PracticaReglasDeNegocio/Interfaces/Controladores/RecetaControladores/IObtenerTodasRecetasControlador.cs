using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores
{
    public interface IObtenerTodasRecetasControlador
    {
        Task<ObtenerTodasRecetasEnvoltorio> ObtenerTodasRecetas();
    }
}