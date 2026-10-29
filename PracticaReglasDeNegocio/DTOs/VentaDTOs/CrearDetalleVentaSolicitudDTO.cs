namespace PracticaReglasDeNegocio.DTOs.VentaDTOs
{
    public class CrearDetalleVentaSolicitudDTO
    {
        // Id de la fila de "producto" (tipo + unidad de venta + precio)
        public int IdUnidadVenta { get; set; }
        public int Cantidad { get; set; }
    }
}
