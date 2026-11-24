using Practica.Entidades.Enums;

namespace PracticaReglasDeNegocio.DTOs.TipoProductoDTOs
{
    // Guarda un producto completo (datos + unidades de venta) de una sola vez.
    public class GuardarProductoSolicitudDTO
    {
        // null o 0 = producto nuevo; con valor = se edita ese producto
        public int? IdTipoProducto { get; set; }
        public string Nombre { get; set; } = "";
        // en un producto nuevo vacío = sin descripción; al editar: null = no se toca, vacío = se borra
        public string? Descripcion { get; set; }
        // lista FINAL de unidades: las que no estén acá (en un producto existente) se quitan
        public List<GuardarUnidadProductoDTO> Unidades { get; set; } = new();
    }

    public class GuardarUnidadProductoDTO
    {
        // 0 = unidad nueva; con valor = unidad existente (solo cambia el precio)
        public int IdUnidadVenta { get; set; }
        public UnidadVentaTipo Unidad { get; set; }
        public decimal Precio { get; set; }
    }
}
