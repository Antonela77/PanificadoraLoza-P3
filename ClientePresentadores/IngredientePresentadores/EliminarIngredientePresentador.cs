using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaPresentadores.RecetaPresentadores
{
    public class EliminarIngredientePresentador : IEliminarIngredientePuertoDeSalida
    {
        public EliminarIngredienteEnvoltorio IngredienteEliminado { get; private set; }

        public EliminarIngredientePresentador()
        {
            IngredienteEliminado = new EliminarIngredienteEnvoltorio();
        }

        public Task Manejar(EliminarIngredienteEnvoltorio envoltorio)
        {
            IngredienteEliminado = envoltorio;
            return Task.CompletedTask;
        }
    }
}