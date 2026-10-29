using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida
{
    public interface IEliminarRecetaPuertoDeSalida
    {
        EliminarRecetaEnvoltorio RecetaEliminada { get; }
        Task Manejar(EliminarRecetaEnvoltorio envoltorio);
    }
}