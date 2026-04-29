using System.ComponentModel.DataAnnotations;

namespace Practica.Blazor.ViewModels.PedidoViewModels
{
    public class CrearPedidoViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un cliente")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente")]
        
        public int IdCliente { get; set; }   // manda al backend el id del cliente seleccionado

        public string? NombreCliente { get; set; } // para que muestre el nombre del cliente en la búsqueda/autocomplete

        public string? ApellidoCliente { get; set; } // para que muestre el apellido del cliente en la búsqueda/autocomplete
        public List<DetallePedido> DetallesPedido { get; set; } = new List<DetallePedido>();

        [Required(ErrorMessage = "Debe ingresar la fecha del pedido.")]
        public DateTime FechaPedido { get; set; } = DateTime.Now;
    }
    
    public class DetallePedido
    {
        [Required(ErrorMessage = "Debe seleccionar un tipo de producto.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto")]
        public int IdTipoProducto { get; set; }

        public string? NombreTipoProducto { get; set; }

        [Required(ErrorMessage = "Debe ingresar la cantidad.")]
        [Range(1, 100, ErrorMessage = "La cantidad debe estar entre 1 y 100")]
        public int Cantidad { get; set; }
    }
}
