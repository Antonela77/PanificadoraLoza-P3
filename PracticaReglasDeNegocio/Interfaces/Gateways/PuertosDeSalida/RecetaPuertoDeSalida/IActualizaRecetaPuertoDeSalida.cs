using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida
{
    public interface IActualizarRecetaPuertoDeSalida
    {
        ActualizarRecetaEnvoltorio RecetaActualizada { get; }
        Task Manejar(ActualizarRecetaEnvoltorio envoltorio);
    }
}