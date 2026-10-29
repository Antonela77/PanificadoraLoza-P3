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
        public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }
}
