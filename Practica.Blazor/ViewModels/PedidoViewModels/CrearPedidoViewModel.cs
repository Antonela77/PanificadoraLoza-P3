using Practica.Entidades.Enums;
using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.PedidoViewModels
{
    public class CrearPedidoViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un cliente")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente")]

        public int IdCliente { get; set; }   // manda al backend el id del cliente seleccionado

        public string? NombreCliente { get; set; } // para que muestre el nombre del cliente en la búsqueda/autocomplete

        public List<DetallePedido> DetallesPedido { get; set; } = new List<DetallePedido>();

        [Required(ErrorMessage = "Debe ingresar la fecha del pedido.")]
        public DateTime FechaPedido { get; set; } = DateTime.Now;
        public TipoEntrega TipoEntrega { get; set; } = TipoEntrega.EnElLocal;

        // FechaEntrega: cuándo el cliente quiere retirar el pedido
        // el sistema valida en el backend que sea al menos 48hs después de ahora
        // el input en el formulario también restringe visualmente la fecha mínima
        [Required(ErrorMessage = "Debe ingresar la fecha de entrega.")]
        public DateTime FechaEntrega { get; set; } = DateTime.Now.AddDays(2); // valor por defecto: 2 días desde hoy
    }


    public class DetallePedido
    {
        [Required(ErrorMessage = "Debe seleccionar un tipo de producto.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto")]
        public int IdTipoProducto { get; set; }
        public string? NombreTipoProducto { get; set; }

        [Required(ErrorMessage = "Debe ingresar la cantidad.")]
        [Range(1, 10000, ErrorMessage = "La cantidad debe estar entre 1 y 10000")]
        public int Cantidad { get; set; }

        public int IdUnidadVenta { get; set; }
        public string NombreUnidad { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => PrecioUnitario * Cantidad;
    }
}