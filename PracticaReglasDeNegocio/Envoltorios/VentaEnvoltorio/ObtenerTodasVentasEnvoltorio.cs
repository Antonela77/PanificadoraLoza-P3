using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.DTOs.VentaDTOs;

namespace PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio
{
    public class ObtenerTodasVentasEnvoltorio
    {
        public List<VentaRespuestaDTO> Ventas { get; set; } = new();
        public List<ValidacionErrorDTO> ErroresValidacion { get; set; } = new();
        public string? Mensaje { get; set; }
    }
}
