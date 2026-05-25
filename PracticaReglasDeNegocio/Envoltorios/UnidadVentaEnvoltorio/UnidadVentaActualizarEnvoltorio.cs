using PracticaReglasDeNegocio.DTOs.ValidacionDTO;

namespace PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio
{
    public class UnidadVentaActualizarEnvoltorio
    {
        public bool Actualizado { get; set; }
        public string? Mensaje { get; set; }
        public List<ValidacionErrorDTO> ErroresValidacion { get; set; } = new();
    }
}