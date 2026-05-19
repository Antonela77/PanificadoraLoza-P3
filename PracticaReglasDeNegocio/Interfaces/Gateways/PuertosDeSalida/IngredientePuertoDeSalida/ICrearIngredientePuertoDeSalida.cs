using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida
{
    public interface ICrearIngredientePuertoDeSalida
    {
        CrearIngredienteEnvoltorio IngredienteCreado { get; }
        Task Manejar(CrearIngredienteEnvoltorio envoltorio);
    }
}