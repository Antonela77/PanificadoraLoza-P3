using Practica.Entidades.Entidades;

namespace PracticaReglasDeNegocio.Interfaces.Repositorios
{
    public interface IRecetaRepositorio : IUnidadDeTrabajo
    {
        Task<List<Receta>> ObtenerTodasRecetas();
        Task<Receta?> ObtenerRecetaPorId(int idReceta);
        Task<Receta?> ObtenerRecetaPorProducto(int idProducto);
        Task CrearReceta(Receta receta);
        Task ActualizarReceta(Receta receta);
        Task BorrarReceta(int idReceta);

        // Ingredientes
        Task CrearIngrediente(IngredienteReceta ingrediente);
        Task<IngredienteReceta?> ObtenerIngredientePorId(int idIngrediente);
        Task ActualizarIngrediente(IngredienteReceta ingrediente);
        Task BorrarIngrediente(int idIngrediente);
        Task<List<IngredienteReceta>> ObtenerIngredientesPorReceta(int idReceta);
    }
}