using Practica.Entidades.Enums;

namespace PracticaReglasDeNegocio.DTOs.VentaDTOs
{
    public class CrearVentaSolicitudDTO
    {
        // Opcional: si no viene, la venta se asigna a "Consumidor final"
        public int? IdCliente { get; set; }

        // Vendedor: usuario logueado
        public int IdUsuario { get; set; }
        public MetodoPago MetodoPago { get; set; } = MetodoPago.Efectivo;
        public TipoEntrega TipoEntrega { get; set; } = TipoEntrega.EnElLocal;
        public DateTime? Fecha { get; set; }
        // Si viene, esta venta reemplaza a otra: la original queda anulada
        public int? CorrigeVentaId { get; set; }
        public List<CrearDetalleVentaSolicitudDTO> Detalles { get; set; } = new();
    }
}
