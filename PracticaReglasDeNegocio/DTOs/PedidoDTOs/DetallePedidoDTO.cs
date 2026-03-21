using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.PedidoDTOs
{
    public class DetallePedidoDTO()
    {

        public int IdProducto { get; set; }   //para enviar al backend el id del tipo de producto
        public string Tipo{ get; set; }
        public int Cantidad { get; set; }
    }
}
