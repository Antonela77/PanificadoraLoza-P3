using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio
{
    public class ObtenerPedidoPorIdEnvoltorio : EnvoltorioBase
    {
        public int IdPedido { get; set; }
        public ListadoPedidoDTO? Pedido { get; set; }
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; }
    }
}
