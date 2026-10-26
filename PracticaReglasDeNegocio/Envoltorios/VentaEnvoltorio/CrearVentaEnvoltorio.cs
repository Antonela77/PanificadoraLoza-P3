using PracticaReglasDeNegocio.DTOs.ValidacionDTO;

namespace PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio
{
    public class CrearVentaEnvoltorio
    {
        public int IdVenta { get; set; }
        public decimal Total { get; set; }
        public string? Mensaje { get; set; }
        public List<ValidacionErrorDTO> ErroresValidacion { get; set; } = new();
    }
}
