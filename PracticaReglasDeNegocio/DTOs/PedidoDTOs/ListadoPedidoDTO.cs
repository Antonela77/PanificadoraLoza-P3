using Practica.Entidades.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.PedidoDTOs
{
    public class ListadoPedidoDTO
    {
        // Propiedades de solo lectura
        public int IdPedido { get; }
        public int IdCliente { get; }
        public string NombreCliente { get; } // Viene de la entidad Cliente
        public string ApellidoCliente { get; } // Viene de la entidad Cliente
        public string Direccion { get; }
        public string Telefono { get; }
        public DateTime FechaPedido { get; }
        public EstadoPedido Estado { get; } //EstadoPedido es de tipo enum
        public TipoEntrega TipoEntrega { get; }
        public DateTime? FechaEntrega { get; }


        // Constructor para garantizar la inmutabilidad.
        // tipoEntrega y fechaEntrega son opcionales, así los demás lugares que usan este DTO siguen funcionando igual.
        public ListadoPedidoDTO(int idPedido, int idCliente, string nombreCliente, string apellidoCliente, string direccion, string telefono, DateTime fechaPedido, EstadoPedido estado, TipoEntrega tipoEntrega = TipoEntrega.EnElLocal, DateTime? fechaEntrega = null)
        {
            IdPedido = idPedido;
            IdCliente = idCliente;
            NombreCliente = nombreCliente;
            ApellidoCliente = apellidoCliente;
            Direccion = direccion;
            Telefono = telefono;
            FechaPedido = fechaPedido;
            Estado = estado;
            TipoEntrega = tipoEntrega;
            FechaEntrega = fechaEntrega;
        }
    }
}
