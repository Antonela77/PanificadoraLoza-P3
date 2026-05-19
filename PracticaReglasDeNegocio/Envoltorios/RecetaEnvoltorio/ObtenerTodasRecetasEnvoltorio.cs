using PracticaReglasDeNegocio.DTOs.RecetaDTOs;

namespace PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio
{
    public class ObtenerTodasRecetasEnvoltorio : EnvoltorioBase
    {
        public List<RecetaRespuestaDTO> Recetas { get; set; } = new List<RecetaRespuestaDTO>();
    }
}