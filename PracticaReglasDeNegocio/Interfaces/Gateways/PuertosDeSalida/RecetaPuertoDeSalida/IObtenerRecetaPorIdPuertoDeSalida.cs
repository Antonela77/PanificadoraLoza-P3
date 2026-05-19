using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida
{
    public interface IObtenerRecetaPorIdPuertoDeSalida
    {
        ObtenerRecetaPorIdEnvoltorio RecetaObtenida { get; }
        Task Manejar(ObtenerRecetaPorIdEnvoltorio envoltorio);
    }
}