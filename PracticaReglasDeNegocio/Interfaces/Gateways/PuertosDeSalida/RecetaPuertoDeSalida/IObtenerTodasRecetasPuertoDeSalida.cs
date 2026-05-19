using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida
{
    public interface IObtenerTodasRecetasPuertoDeSalida
    {
        ObtenerTodasRecetasEnvoltorio RecetasObtenidas { get; }
        Task Manejar(ObtenerTodasRecetasEnvoltorio envoltorio);
    }
}