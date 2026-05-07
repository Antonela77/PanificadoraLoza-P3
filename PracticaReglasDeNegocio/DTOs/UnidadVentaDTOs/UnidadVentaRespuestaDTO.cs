using Practica.Entidades.Enums;

namespace PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs
{
    public class UnidadVentaRespuestaDTO
    {
        public int IdUnidadVenta { get; set; }
        public int IdTipoProducto { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public UnidadVentaTipo Unidad { get; set; }
        public decimal Precio { get; set; }
    }
}