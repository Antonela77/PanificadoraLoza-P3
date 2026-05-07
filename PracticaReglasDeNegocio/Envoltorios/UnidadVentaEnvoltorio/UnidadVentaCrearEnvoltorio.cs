using PracticaReglasDeNegocio.DTOs.ValidacionDTO;

namespace PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio
{
    public class UnidadVentaCrearEnvoltorio
    {
        public bool Guardado { get; set; }
        public string? Mensaje { get; set; }
        public List<ValidacionErrorDTO> ErroresValidacion { get; set; } = new();
    }
}