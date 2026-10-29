using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;

namespace PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio
{
    public class ObtenerRecetaPorIdEnvoltorio : EnvoltorioBase
    {
        public RecetaRespuestaDTO? Receta { get; set; }
        public List<ValidacionErrorDTO> ErroresValidacion { get; set; } = new List<ValidacionErrorDTO>();
    }
}