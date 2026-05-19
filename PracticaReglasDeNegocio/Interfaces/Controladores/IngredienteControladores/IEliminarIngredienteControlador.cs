using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.IngredienteControladores
{
    public interface IEliminarIngredienteControlador
    {
        Task<EliminarIngredienteEnvoltorio> EliminarIngrediente(int idIngrediente);
    }
}