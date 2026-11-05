using PracticaReglasDeNegocio.DTOs.ReporteDTOs;
using PracticaReglasDeNegocio.Envoltorios.ReporteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ReportePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ReportePuertosDeEntrada;

namespace PracticaCasosDeUso.CasosDeUso.ReporteCasosDeUso
{
    public class ObtenerReporteCasoDeUso : IObtenerReportePuertoDeEntrada
    {
        private readonly IReporteRepositorio _repositorio;
        private readonly IObtenerReportePuertoDeSalida _presentador;

        public ObtenerReporteCasoDeUso(IReporteRepositorio repositorio, IObtenerReportePuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar()
        {
            var envoltorio = new ReporteEnvoltorio();

            var reporte = new ReporteRespuestaDTO
            {
                PedidosHoy = await _repositorio.ObtenerPedidosHoy(),
                PedidosPendientes = await _repositorio.ObtenerPedidosPendientes(),
                EntregadosHoy = await _repositorio.ObtenerEntregadosHoy(),
                ClientesRegistrados = await _repositorio.ObtenerClientesRegistrados(),
                PedidosUltimos7Dias = await _repositorio.ObtenerPedidosUltimos7Dias(),
                Top5Productos = await _repositorio.ObtenerTop5Productos(),
                UltimosPedidos = await _repositorio.ObtenerUltimosPedidos(),
                ResumenVentasMes = await _repositorio.ObtenerResumenVentasMes()
            };

            envoltorio.Reporte = reporte;
            envoltorio.Mensaje = "Reporte obtenido correctamente";
            await _presentador.Manejar(envoltorio);
        }
    }
}