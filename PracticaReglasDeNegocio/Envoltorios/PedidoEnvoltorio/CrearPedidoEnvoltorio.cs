using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio
{
    public class CrearPedidoEnvoltorio : EnvoltorioBase
    {
       
        public List<ValidacionErrorDTO>? ErroresValidacion { get; set; }
        public bool Guardado { get; set; } //si se creó bien el cliente, IdCliente va a contener el id

    }    
}
