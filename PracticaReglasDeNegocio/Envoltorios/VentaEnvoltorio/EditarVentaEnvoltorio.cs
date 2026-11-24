using PracticaReglasDeNegocio.DTOs.ValidacionDTO;

namespace PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio
{
    public class EditarVentaEnvoltorio
    {
        public int IdVenta { get; set; }
        public string? Mensaje { get; set; }
        public List<ValidacionErrorDTO> ErroresValidacion { get; set; } = new();
    }
}
