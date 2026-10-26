using Practica.Entidades.Entidades;

namespace PracticaReglasDeNegocio.Interfaces.Repositorios
{
    public interface IVentaRepositorio : IUnidadDeTrabajo
    {
        Task<List<Venta>> ObtenerTodasVentas();
        Task<Venta?> ObtenerVentaPorId(int idVenta);
        Task CrearVenta(Venta venta);
        Task<UnidadVenta?> ObtenerUnidadVentaPorId(int idUnidadVenta);
        Task<bool> ExisteCliente(int idCliente);
        Task<Cliente?> ObtenerClienteConsumidorFinal();
    }
}
