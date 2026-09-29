using PracticaReglasDeNegocio.DTOs.ValidacionDTO;

namespace PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio
{
    public class ActualizarRecetaEnvoltorio : EnvoltorioBase
    {
        public int IdReceta { get; set; }
        public List<ValidacionErrorDTO>? Errores { get; set; }
    }
}