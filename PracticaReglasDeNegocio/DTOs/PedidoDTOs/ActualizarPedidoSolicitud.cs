using Practica.Entidades.Enums;

namespace PracticaReglasDeNegocio.DTOs.PedidoDTOs
{
    public class ActualizarPedidoSolicitud
    {
        public int IdPedido { get; set; }
        public EstadoPedido Estado { get; set; }

        // nullable porque solo se completa cuando el estado es Entregado
        public MetodoPago? MetodoPago { get; set; }

        // usuario que registra el cambio: al entregar un pedido, es el vendedor de la venta que se genera
        public int IdUsuario { get; set; }

        public ActualizarPedidoSolicitud(int idPedido, EstadoPedido estado, MetodoPago? metodoPago = null, int idUsuario = 0)
        {
            IdPedido = idPedido;
            Estado = estado;
            MetodoPago = metodoPago;
            IdUsuario = idUsuario;
        }
    }
}