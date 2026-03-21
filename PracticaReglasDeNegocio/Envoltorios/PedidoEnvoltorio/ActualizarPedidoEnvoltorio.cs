using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio
{
    public class ActualizarPedidoEnvoltorio : EnvoltorioBase
    {
        public int IdPedido { get; set; }
        public ActualizarPedidoSolicitud? EstadoPedidoActualizado { get; set; }
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; }
    }
}
