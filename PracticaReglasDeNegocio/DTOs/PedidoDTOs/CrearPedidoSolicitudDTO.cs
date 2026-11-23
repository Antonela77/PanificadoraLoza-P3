using Practica.Entidades.Enums;

namespace PracticaReglasDeNegocio.DTOs.PedidoDTOs
{
    public class CrearPedidoSolicitudDTO
    {
        public CrearPedidoSolicitudDTO(int idCliente, DateTime fechaPedido, DateTime fechaEntrega, List<DetallePedidoDTO> detallesPedido)
        {
            IdCliente = idCliente;
            FechaPedido = fechaPedido;
            FechaEntrega = fechaEntrega; // fecha en que el cliente retira el pedido
            DetallesPedido = detallesPedido;
        }

        public int IdCliente { get; set; }
        public DateTime FechaPedido { get; set; }
        public DateTime FechaEntrega { get; set; }
        public List<DetallePedidoDTO> DetallesPedido { get; set; } = new List<DetallePedidoDTO>();
        public TipoEntrega TipoEntrega { get; set; } = TipoEntrega.EnElLocal;
    }

}
