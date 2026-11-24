using Practica.Entidades.Enums;

namespace PracticaReglasDeNegocio.DTOs.VentaDTOs
{
    public class EditarVentaSolicitudDTO
    {
        public int IdVenta { get; set; }
        // usuario que realiza la edición (queda registrado)
        public int IdUsuario { get; set; }
        // null o 0 = Consumidor final
        public int? IdCliente { get; set; }
        public MetodoPago MetodoPago { get; set; } = MetodoPago.Efectivo;
        public TipoEntrega TipoEntrega { get; set; } = TipoEntrega.EnElLocal;
        // null = se conserva la fecha actual de la venta
        public DateTime? Fecha { get; set; }
        public List<CrearDetalleVentaSolicitudDTO> Detalles { get; set; } = new();
    }
}
