namespace Practica.Blazor.ViewModels.ReporteViewModels
{
    public class ReporteViewModel
    {
        public int PedidosHoy { get; set; }
        public int PedidosPendientes { get; set; }
        public int EntregadosHoy { get; set; }
        public int ClientesRegistrados { get; set; }
        public List<PedidosPorDiaViewModel> PedidosUltimos7Dias { get; set; }
        public List<ProductoMasPedidoViewModel> Top5Productos { get; set; }
        public List<UltimoPedidoViewModel> UltimosPedidos { get; set; }
        public ResumenVentasMesViewModel? ResumenVentasMes { get; set; }
    }

    public class PedidosPorDiaViewModel
    {
        public string Dia { get; set; }
        public string Fecha { get; set; }
        public int Cantidad { get; set; }
    }

    public class ProductoMasPedidoViewModel
    {
        public int Posicion { get; set; }
        public string NombreProducto { get; set; }
        public int TotalUnidades { get; set; }
    }

    public class UltimoPedidoViewModel
    {
        public int IdPedido { get; set; }
        public string NombreCliente { get; set; }
        public DateTime FechaPedido { get; set; }
        public string Estado { get; set; }
    }
    

    public class ResumenVentasMesViewModel
    {
        public decimal Facturacion { get; set; }
        public int CantidadVentas { get; set; }
        public decimal PromedioPorOperacion { get; set; }
    }
}