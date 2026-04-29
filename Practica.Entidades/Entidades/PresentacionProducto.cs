using Practica.Entidades.Comun;
using Practica.Entidades.Enums;

namespace Practica.Entidades.Entidades
{
    public class PresentacionProducto : EntidadComun
    {
        // FK hacia tipoproducto — a qué producto pertenece esta presentación
        public int IdTipoProducto { get; set; }

        // Unidad de venta: Unidad, MediaDocena, Docena, Kilo
        // Se guarda como INT en la base gracias al enum
        public UnidadVenta Unidad { get; set; }

        // Precio de venta para esta presentación
        public decimal Precio { get; set; }

        // Navegación — permite acceder a los datos del tipo de producto
        // desde una presentación sin hacer una consulta extra
        // después
        public Producto? TipoProducto { get; set; }
    }
}