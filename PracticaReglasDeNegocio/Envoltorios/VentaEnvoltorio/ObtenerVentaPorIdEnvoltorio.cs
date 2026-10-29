using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.DTOs.VentaDTOs;

namespace PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio
{
    public class ObtenerVentaPorIdEnvoltorio
    {
        public VentaRespuestaDTO? Venta { get; set; }
        public List<ValidacionErrorDTO> ErroresValidacion { get; set; } = new();
    }
}
