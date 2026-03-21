using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio
{
    public class ObtenerDetalleEnvoltorio : EnvoltorioBase
    {
        public ListadoPedidoDTO Pedido { get; set; }
       // Datos del pedido y cliente
        public List<DetallePedidoDTO> Detalles { get; set; } = new(); // Cada producto del pedido
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; }
    }
}
