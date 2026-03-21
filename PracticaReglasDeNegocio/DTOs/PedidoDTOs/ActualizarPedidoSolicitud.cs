using Practica.Entidades.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.PedidoDTOs
{
    public class ActualizarPedidoSolicitud
    {
        public ActualizarPedidoSolicitud(int idPedido, EstadoPedido estado)
        {
            IdPedido = idPedido;
            Estado = estado;
        }

        public int IdPedido { get; }
        
        public EstadoPedido Estado { get; } //EstadoPedido es de tipo enum
    }
}
