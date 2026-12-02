using Practica.Entidades.Enums;

namespace Practica.Blazor.ViewModels.PedidoViewModels
{
    public class PedidoRespuestaViewModel
    {
        public int IdPedido { get; set; }

        public DateTime FechaPedido { get; set; }
        public string Producto { get; set; }
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public string ApellidoCliente { get; set; }
        public EstadoPedido Estado { get; set; }
        public DateTime? FechaEntrega { get; set; }

    }
}
