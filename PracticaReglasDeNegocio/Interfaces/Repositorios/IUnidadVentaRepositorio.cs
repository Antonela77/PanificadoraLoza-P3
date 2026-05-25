using Practica.Entidades.Entidades;

namespace PracticaReglasDeNegocio.Interfaces.Repositorios
{
    public interface IUnidadVentaRepositorio
    {
        Task CrearUnidadVenta(UnidadVenta unidadVenta);
        Task<List<UnidadVenta>> ObtenerPorTipoProducto(int idTipoProducto);
        Task<UnidadVenta?> ObtenerPorId(int idUnidadVenta);
        Task BorrarUnidadVenta(int idUnidadVenta);
        Task GuardarCambios();
    }
}