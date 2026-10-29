using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaPresentadores.RecetaPresentadores
{
    public class EliminarRecetaPresentador : IEliminarRecetaPuertoDeSalida
    {
        public EliminarRecetaEnvoltorio RecetaEliminada { get; private set; }

        public EliminarRecetaPresentador()
        {
            RecetaEliminada = new EliminarRecetaEnvoltorio();
        }

        public Task Manejar(EliminarRecetaEnvoltorio envoltorio)
        {
            RecetaEliminada = envoltorio;
            return Task.CompletedTask;
        }
    }
}