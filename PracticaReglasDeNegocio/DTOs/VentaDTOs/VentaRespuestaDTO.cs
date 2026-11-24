namespace PracticaReglasDeNegocio.DTOs.VentaDTOs
{
    public class VentaRespuestaDTO
    {
        public int IdVenta { get; set; }
        public DateTime Fecha { get; set; }
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; } = "";
        public int IdUsuario { get; set; }
        public string NombreVendedor { get; set; } = "";
        public int Estado { get; set; }
        public string EstadoNombre { get; set; } = "";
        public string? MotivoAnulacion { get; set; }
        public decimal Total { get; set; }
        public int MetodoPago { get; set; }
        public string MetodoPagoNombre { get; set; } = "";
        public int TipoEntrega { get; set; }
        public string TipoEntregaNombre { get; set; } = "";
        public DateTime FechaRegistro { get; set; }
        public int? IdVentaCorregida { get; set; }
        public List<DetalleVentaRespuestaDTO> Detalles { get; set; } = new();
        public DateTime? FechaEdicion { get; set; }
        public string? NombreUsuarioEdicion { get; set; }
    }
}
