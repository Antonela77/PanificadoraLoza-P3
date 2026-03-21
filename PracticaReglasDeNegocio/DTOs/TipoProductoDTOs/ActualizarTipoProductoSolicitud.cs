using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.TipoProductoDTOs
{
    public class ActualizarTipoProductoSolicitud
    {
        public ActualizarTipoProductoSolicitud(int idTipoProducto, string tipoProd)
        {
            IdTipoProducto = idTipoProducto;
            TipoProd = tipoProd;
        }

        public int IdTipoProducto { get; set; }
        public string TipoProd { get; set; }
    }
}
