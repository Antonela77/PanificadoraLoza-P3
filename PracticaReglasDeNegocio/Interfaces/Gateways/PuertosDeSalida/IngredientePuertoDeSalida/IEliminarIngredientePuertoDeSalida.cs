using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida
{
    public interface IEliminarIngredientePuertoDeSalida
    {
        EliminarIngredienteEnvoltorio IngredienteEliminado { get; }
        Task Manejar(EliminarIngredienteEnvoltorio envoltorio);
    }
}