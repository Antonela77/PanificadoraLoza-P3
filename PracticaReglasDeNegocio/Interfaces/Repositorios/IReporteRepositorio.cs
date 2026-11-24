using PracticaReglasDeNegocio.DTOs.ReporteDTOs;

public interface IReporteRepositorio
{
    Task<int> ObtenerPedidosHoy();
    Task<int> ObtenerPedidosPendientes();
    Task<int> ObtenerEntregadosHoy();
    Task<int> ObtenerClientesRegistrados();
    Task<List<PedidosPorDiaDTO>> ObtenerPedidosUltimos7Dias();
    Task<List<ProductoMasPedidoDTO>> ObtenerTop5Productos();
    Task<List<UltimoPedidoDTO>> ObtenerUltimosPedidos();
    Task<ResumenVentasMesDTO> ObtenerResumenVentasMes();
}