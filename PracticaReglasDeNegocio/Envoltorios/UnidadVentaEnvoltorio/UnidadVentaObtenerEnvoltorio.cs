using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;

namespace PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio
{
    public class UnidadVentaObtenerEnvoltorio
    {
        public List<UnidadVentaRespuestaDTO> Unidades { get; set; } = new();
        public string? Mensaje { get; set; }
        public List<ValidacionErrorDTO> Errores { get; set; } = new();
    }
}