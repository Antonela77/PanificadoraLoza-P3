namespace PracticaReglasDeNegocio.DTOs.VentaDTOs
{
    public class CrearVentaSolicitudDTO
    {
        // Opcional: si no viene, la venta se asigna a "Consumidor final"
        public int? IdCliente { get; set; }

        // Vendedor: usuario logueado
        public int IdUsuario { get; set; }

        public List<CrearDetalleVentaSolicitudDTO> Detalles { get; set; } = new();
    }
}
