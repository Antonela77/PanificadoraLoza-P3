using Practica.Entidades.Comun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
