using Practica.Blazor.ViewModels.ReporteViewModels;
using PracticaReglasDeNegocio.Envoltorios.ReporteEnvoltorio;
using System.Net.Http.Json;

namespace Practica.Blazor.Services.ReporteService
{
    public class ReporteService : IReporteService
    {
        private readonly HttpClient _http;

        public ReporteService(HttpClient http)
        {
            _http = http;
        }

        public async Task<ReporteViewModel> ObtenerReporteAsync()
        {
            var response = await _http.GetFromJsonAsync<ReporteEnvoltorio>("reporte");

            if (response?.Errores != null && response.Errores.Any())
                throw new Exception(response.Errores.First().ErrorMessage);

            if (response?.Reporte == null)
                throw new Exception("No se pudo obtener el reporte.");

            var r = response.Reporte;
            return new ReporteViewModel
            {
                PedidosHoy = r.PedidosHoy,
                PedidosPendientes = r.PedidosPendientes,
                EntregadosHoy = r.EntregadosHoy,
                ClientesRegistrados = r.ClientesRegistrados,
                PedidosUltimos7Dias = r.PedidosUltimos7Dias.Select(d => new PedidosPorDiaViewModel
                {
                    Dia = d.Dia,
                    Fecha = d.Fecha,
                    Cantidad = d.Cantidad
                }).ToList(),
                Top5Productos = r.Top5Productos.Select(p => new ProductoMasPedidoViewModel
                {
                    Posicion = p.Posicion,
                    NombreProducto = p.NombreProducto,
                    TotalUnidades = p.TotalUnidades
                }).ToList(),
                UltimosPedidos = r.UltimosPedidos.Select(u => new UltimoPedidoViewModel
                {
                    IdPedido = u.IdPedido,
                    NombreCliente = u.NombreCliente,
                    FechaPedido = u.FechaPedido,
                    Estado = u.Estado
                }).ToList(),
              
                ResumenVentasMes = r.ResumenVentasMes == null ? null : new ResumenVentasMesViewModel
                {
                    Facturacion = r.ResumenVentasMes.Facturacion,
                    CantidadVentas = r.ResumenVentasMes.CantidadVentas,
                    PromedioPorOperacion = r.ResumenVentasMes.PromedioPorOperacion
                }
            };
        }
    }
}