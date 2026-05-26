using Practica.Entidades.Enums;

namespace PracticaReglasDeNegocio.DTOs.PedidoDTOs
{
    public class ActualizarPedidoSolicitud
    {
        public int IdPedido { get; set; }
        public EstadoPedido Estado { get; set; }

        // nullable porque solo se completa cuando el estado es Entregado
        public MetodoPago? MetodoPago { get; set; }

        public ActualizarPedidoSolicitud(int idPedido, EstadoPedido estado, MetodoPago? metodoPago = null)
        {
            IdPedido = idPedido;
            Estado = estado;
            MetodoPago = metodoPago;
        }
    }
}