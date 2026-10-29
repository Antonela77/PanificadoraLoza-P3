using PracticaReglasDeNegocio.DTOs.ValidacionDTO;

namespace PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio
{
    public class ActualizarIngredienteEnvoltorio : EnvoltorioBase
    {
        public int IdIngrediente { get; set; }
        public List<ValidacionErrorDTO>? Errores { get; set; }
    }
}