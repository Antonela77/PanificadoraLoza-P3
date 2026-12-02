using Practica.Entidades.Enums;
using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.PedidoViewModels
{
    public class DetallePedidoViewModel
    {
        public int IdPedido { get; set; }
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public string ApellidoCliente { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaPedido { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public DateTime? FechaCambioEstado { get; set; }
        public TipoEntrega TipoEntrega { get; set; }

        // Lista de productos del pedido
        public List<DetalleProductoViewModel> Detalles { get; set; } = new();
        public EstadoPedido Estado { get; set; }
    }
    public class DetalleProductoViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un producto")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto")]
        public int IdProducto { get; set; }
        public string Tipo { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria")]
        [Range(1, 9999, ErrorMessage = "La cantidad debe estar entre 1 y 100")]
        public int Cantidad { get; set; }

        public int IdUnidadVenta { get; set; }
        public string? NombreUnidad { get; set; }

        // 0 en los pedidos anteriores al registro de precios
        public decimal Precio { get; set; }
        public decimal Subtotal => Precio * Cantidad;
    }
}
