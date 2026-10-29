using Practica.Entidades.Comun;

namespace Practica.Entidades.Entidades
{
    public class DetalleVenta : EntidadComun
    {
        public int IdVenta { get; set; }

        // Apunta a la fila de la tabla "producto" (tipo de producto + unidad de venta + precio)
        public int IdUnidadVenta { get; set; }

        public int Cantidad { get; set; }

        // Precio congelado al momento de la venta (no cambia si luego se modifica el precio de lista)
        public decimal Precio { get; set; }

        public Venta? Venta { get; set; }
        public UnidadVenta? UnidadVenta { get; set; }
    }
}
