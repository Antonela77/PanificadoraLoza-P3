using Practica.Entidades.Comun;

namespace Practica.Entidades.Entidades
{
    public class DetallePedido : EntidadComun
    {
        public DetallePedido(int idPedido, int idProducto, int cantidad)
        {
            IdPedido = idPedido;
            IdProducto = idProducto;
            Cantidad = cantidad;

        }

        //public int Id { get; set; } 
        public int IdPedido { get; set; }

        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public float Precio { get; set; }
        public Producto Producto { get; set; }
        public Pedido Pedido { get; set; }
        public int? IdUnidadVenta { get; set; }
        public UnidadVenta? UnidadVenta { get; set; }
    }
}
