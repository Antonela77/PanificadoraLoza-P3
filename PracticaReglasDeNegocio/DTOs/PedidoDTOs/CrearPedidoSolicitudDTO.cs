using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.PedidoDTOs
{
    public class CrearPedidoSolicitudDTO
    {
        public CrearPedidoSolicitudDTO(int idCliente, DateTime fechaPedido, List<DetallePedidoDTO> detallesPedido)
        {
            IdCliente = idCliente;
            FechaPedido = fechaPedido;
            DetallesPedido = detallesPedido;
        }

        public int IdCliente { get; set; }            
        public DateTime FechaPedido { get; set; }

        public List<DetallePedidoDTO> DetallesPedido { get; set; } = new List<DetallePedidoDTO>();
    }
    
}
