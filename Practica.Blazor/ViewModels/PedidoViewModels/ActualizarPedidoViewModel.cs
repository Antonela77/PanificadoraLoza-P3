using Practica.Entidades.Enums;

namespace Practica.Blazor.ViewModels.PedidoViewModels
{
    public class ActualizarPedidoViewModel
    {
        public int IdPedido { get; set; }
        public EstadoPedido Estado { get; set; }

        // nullable — solo es obligatorio cuando Estado == Entregado
        public MetodoPago? MetodoPago { get; set; }
    }
}