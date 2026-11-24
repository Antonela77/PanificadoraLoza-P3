using Practica.Entidades.Comun;
using Practica.Entidades.Enums;

namespace Practica.Entidades.Entidades
{
    public class Venta : EntidadComun
    {
        public DateTime Fecha { get; set; }
        public int IdCliente { get; set; }
        public int IdUsuario { get; set; }
        public EstadoVenta Estado { get; set; }
        public string? MotivoAnulacion { get; set; }
        public Cliente? Cliente { get; set; }
        public Usuarios? Usuario { get; set; }
        public MetodoPago MetodoPago { get; set; } = MetodoPago.Efectivo;
        public TipoEntrega TipoEntrega { get; set; } = TipoEntrega.EnElLocal;
        public int? IdVentaCorregida { get; set; }
        public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
        public int? IdPedido { get; set; }
        public DateTime? FechaEdicion { get; set; }
        public int? IdUsuarioEdicion { get; set; }
        public Usuarios? UsuarioEdicion { get; set; }
    }
}
