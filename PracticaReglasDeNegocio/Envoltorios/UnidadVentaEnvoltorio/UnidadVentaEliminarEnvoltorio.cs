using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;

namespace PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio
{
    public class UnidadVentaEliminarEnvoltorio
    {
        public bool Eliminado { get; set; }
        public string? Mensaje { get; set; }
        public List<ValidacionErrorDTO> Errores { get; set; } = new();
    }
}