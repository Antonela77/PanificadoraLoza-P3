using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaPresentadores.RecetaPresentadores
{
    public class ActualizarIngredientePresentador : IActualizarIngredientePuertoDeSalida
    {
        public ActualizarIngredienteEnvoltorio IngredienteActualizado { get; private set; }

        public ActualizarIngredientePresentador()
        {
            IngredienteActualizado = new ActualizarIngredienteEnvoltorio();
        }

        public Task Manejar(ActualizarIngredienteEnvoltorio envoltorio)
        {
            IngredienteActualizado = envoltorio;
            return Task.CompletedTask;
        }
    }
}