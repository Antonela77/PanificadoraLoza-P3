namespace PracticaReglasDeNegocio.DTOs.ReporteDTOs
{
    public class ReporteRespuestaDTO
    {
        public int PedidosHoy { get; set; }
        public int PedidosPendientes { get; set; }
        public int EntregadosHoy { get; set; }
        public int ClientesRegistrados { get; set; }
        public List<PedidosPorDiaDTO> PedidosUltimos7Dias { get; set; }
        public List<ProductoMasPedidoDTO> Top5Productos { get; set; }
        public List<UltimoPedidoDTO> UltimosPedidos { get; set; }
        public ResumenVentasMesDTO ResumenVentasMes { get; set; }
    }

    public class PedidosPorDiaDTO
    {
        public string Dia { get; set; }
        public string Fecha { get; set; }
        public int Cantidad { get; set; }
    }

    public class ProductoMasPedidoDTO
    {
        public int Posicion { get; set; }
        public string NombreProducto { get; set; }
        public int TotalUnidades { get; set; }
    }

    public class UltimoPedidoDTO
    {
        public int IdPedido { get; set; }
        public string NombreCliente { get; set; }
        public DateTime FechaPedido { get; set; }
        public string Estado { get; set; }
    }

    public class ResumenVentasMesDTO
    {
        public decimal Facturacion { get; set; }
        public int CantidadVentas { get; set; }
        public decimal PromedioPorOperacion { get; set; }
    }
}