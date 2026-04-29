using Practica.Entidades.Entidades;

namespace PracticaReglasDeNegocio.Interfaces.Repositorios
{
    public interface IPresentacionRepositorio
    {
        Task CrearPresentacion(PresentacionProducto presentacion);
        Task<List<PresentacionProducto>> ObtenerPorTipoProducto(int idTipoProducto);
        Task<PresentacionProducto?> ObtenerPorId(int idPresentacion);
        Task BorrarPresentacion(int idPresentacion);
        Task GuardarCambios();
    }
}