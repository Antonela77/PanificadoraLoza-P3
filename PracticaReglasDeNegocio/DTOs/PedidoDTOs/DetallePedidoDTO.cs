namespace PracticaReglasDeNegocio.DTOs.PedidoDTOs
{
    public class DetallePedidoDTO
    {
        public int IdProducto { get; set; }
        public string? Tipo { get; set; }
        public int Cantidad { get; set; }
        public int IdUnidadVenta { get; set; }
        public string? NombreUnidad { get; set; }
        public decimal Precio { get; set; }
    }
}
