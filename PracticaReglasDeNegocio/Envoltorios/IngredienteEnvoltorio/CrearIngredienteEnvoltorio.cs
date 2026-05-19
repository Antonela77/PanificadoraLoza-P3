using PracticaReglasDeNegocio.DTOs.ValidacionDTO;

namespace PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio
{
    public class CrearIngredienteEnvoltorio : EnvoltorioBase
    {
        public int IdIngrediente { get; set; }
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; }
    }
}