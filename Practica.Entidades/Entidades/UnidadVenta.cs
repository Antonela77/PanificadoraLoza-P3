using Practica.Entidades.Comun;
using Practica.Entidades.Enums;

namespace Practica.Entidades.Entidades
{
    public class UnidadVenta : EntidadComun
    {
        public int IdTipoProducto { get; set; }
        public UnidadVentaTipo Unidad { get; set; }
        public decimal Precio { get; set; }
        public Producto? TipoProducto { get; set; }
    }
}