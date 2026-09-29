using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida
{
    public interface IActualizarIngredientePuertoDeSalida
    {
        ActualizarIngredienteEnvoltorio IngredienteActualizado { get; }
        Task Manejar(ActualizarIngredienteEnvoltorio envoltorio);
    }
}