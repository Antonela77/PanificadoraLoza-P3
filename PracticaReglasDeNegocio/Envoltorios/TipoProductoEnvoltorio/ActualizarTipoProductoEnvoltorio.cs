using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;

namespace PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio
{
    public class ActualizarTipoProductoEnvoltorio : EnvoltorioBase
    {
        public int IdTipoProducto { get; set; }
        public TipoProductoRespuestaDTO? TipoProductoActualizado { get; set; }
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; } // aca van los errores de validación si los hay
    }
}
