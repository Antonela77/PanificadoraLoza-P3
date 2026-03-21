using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio
{
    public class ObtenerTodosPedidoEnvoltorio : EnvoltorioBase
    {
        public List<ListadoPedidoDTO>? Pedidos { get; set; }
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; }
    }
}
