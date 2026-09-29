using PracticaReglasDeNegocio.DTOs.ValidacionDTO;

namespace PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio
{
    public class CrearRecetaEnvoltorio : EnvoltorioBase
    {
        public int IdReceta { get; set; }
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; }
    }
}