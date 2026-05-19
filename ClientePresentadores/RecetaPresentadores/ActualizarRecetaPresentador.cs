using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaPresentadores.RecetaPresentadores
{
    public class ActualizarRecetaPresentador : IActualizarRecetaPuertoDeSalida
    {
        public ActualizarRecetaEnvoltorio RecetaActualizada { get; private set; }

        public ActualizarRecetaPresentador()
        {
            RecetaActualizada = new ActualizarRecetaEnvoltorio();
        }

        public Task Manejar(ActualizarRecetaEnvoltorio envoltorio)
        {
            RecetaActualizada = envoltorio;
            return Task.CompletedTask;
        }
    }
}