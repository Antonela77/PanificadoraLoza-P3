using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.PedidoDTOs
{
    public class PedidoRespuestaDTO
    {
        public PedidoRespuestaDTO(int idPedido, int idCliente, string nombreCliente, string apellidoCliente, string direccion, string telefono, int idTipoProducto, string tipoProducto, int cantidad, DateTime fechaPedido)
        {
            IdPedido = idPedido;
            IdCliente = idCliente;
            NombreCliente = nombreCliente;
            ApellidoCliente = apellidoCliente;
            Direccion = direccion;
            Telefono = telefono;
            IdTipoProducto = idTipoProducto;
            TipoProducto = tipoProducto;
            Cantidad = cantidad;
            FechaPedido = fechaPedido;
        }

        public int IdPedido { get;  }
        public int IdCliente { get;  }
        public string NombreCliente { get; }
        public string ApellidoCliente { get; }
        public string Direccion { get;  }
        public string Telefono { get; }
        public int IdTipoProducto { get; }
        public string TipoProducto { get; }
        public int Cantidad { get; }
        public DateTime FechaPedido { get; }
    }
}
