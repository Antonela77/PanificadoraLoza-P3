using PracticaReglasDeNegocio.Envoltorios.ReporteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.ReporteControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ReportePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ReportePuertosDeSalida;

namespace PracticaControladores.ReporteControladores
{
    public class ObtenerReporteControlador : IObtenerReporteControlador
    {
        private readonly IObtenerReportePuertoDeEntrada _puertoDeEntrada;
        private readonly IObtenerReportePuertoDeSalida _presentador;

        public ObtenerReporteControlador(IObtenerReportePuertoDeEntrada puertoDeEntrada, IObtenerReportePuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ReporteEnvoltorio> ObtenerReporte()
        {
            await _puertoDeEntrada.Manejar();
            return _presentador.ReporteObtenido;
        }
    }
}