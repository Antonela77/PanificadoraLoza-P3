using Practica.Entidades.Entidades;

namespace PracticaReglasDeNegocio.Interfaces.Repositorios
{
    public interface ITipoProductoRepositorio : IUnidadDeTrabajo
    {
        Task<Producto> ObtenerTipoProductoPorId(int idTipoProducto);
        Task CrearTipoProducto(Producto tipoProducto);
        Task ActualizarTipoProducto(Producto tipoProducto);
        Task BorrarTipoProducto(int idTipoProducto);
        Task<List<Producto>> ObtenerTodosTipoProducto();

        // cuenta las unidades de venta activas de un tipo de producto
        Task<int> ContarUnidadesVentaPorTipoProducto(int idTipoProducto);
    }
}