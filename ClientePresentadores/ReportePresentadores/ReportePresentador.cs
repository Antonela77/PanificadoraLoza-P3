using PracticaReglasDeNegocio.Envoltorios.ReporteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ReportePuertosDeSalida;

namespace PracticaPresentadores.ReportePresentadores
{
    public class ReportePresentador : IObtenerReportePuertoDeSalida
    {
        public ReporteEnvoltorio ReporteObtenido { get; private set; }

        public Task Manejar(ReporteEnvoltorio envoltorio)
        {
            ReporteObtenido = envoltorio;
            return Task.CompletedTask;
        }
    }
}