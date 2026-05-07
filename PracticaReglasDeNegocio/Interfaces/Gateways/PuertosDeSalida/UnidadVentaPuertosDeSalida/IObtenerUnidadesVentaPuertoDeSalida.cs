using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida
{
    public interface IObtenerUnidadesVentaPuertoDeSalida
    {
        UnidadVentaObtenerEnvoltorio UnidadesObtenidas { get; }
        Task Manejar(UnidadVentaObtenerEnvoltorio envoltorio);
    }
}