using PracticaReglasDeNegocio.Envoltorios.ReporteEnvoltorio;


namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ReportePuertosDeSalida
{
    public interface IObtenerReportePuertoDeSalida
    {
        ReporteEnvoltorio ReporteObtenido { get; }
        Task Manejar(ReporteEnvoltorio envoltorio);
    }
}
