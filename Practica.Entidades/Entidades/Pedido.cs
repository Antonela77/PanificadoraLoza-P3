using Practica.Entidades.Comun;
using Practica.Entidades.Enums;

namespace Practica.Entidades.Entidades
{
    public class Pedido : EntidadComun
    {

        public DateTime FechaPedido { get; set; }
        public DateTime? FechaEntrega { get; set; }
        //estado del pedido que por defecto es pendiente , viene del enum EstadoPedido
        public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
        // claves foráneas 
        public int IdCliente { get; set; }
        public Cliente? Cliente { get; set; }
        public MetodoPago? MetodoPago { get; set; }
        public TipoEntrega TipoEntrega { get; set; } = TipoEntrega.EnElLocal;
        public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();

    }
}
