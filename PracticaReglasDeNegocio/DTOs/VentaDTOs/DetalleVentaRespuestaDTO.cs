namespace PracticaReglasDeNegocio.DTOs.VentaDTOs
{
    public class DetalleVentaRespuestaDTO
    {
        public int IdDetalleVenta { get; set; }
        public int IdUnidadVenta { get; set; }
        public string NombreProducto { get; set; } = "";
        public string Unidad { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Subtotal { get; set; }
    }
}
