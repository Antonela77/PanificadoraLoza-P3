using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaPresentadores.RecetaPresentadores
{
    public class CrearIngredientePresentador : ICrearIngredientePuertoDeSalida
    {
        public CrearIngredienteEnvoltorio IngredienteCreado { get; private set; }

        public CrearIngredientePresentador()
        {
            IngredienteCreado = new CrearIngredienteEnvoltorio();
        }

        public Task Manejar(CrearIngredienteEnvoltorio envoltorio)
        {
            IngredienteCreado = envoltorio;
            return Task.CompletedTask;
        }
    }
}