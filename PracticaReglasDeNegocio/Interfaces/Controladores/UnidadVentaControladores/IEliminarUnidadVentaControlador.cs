using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.UnidadVentaControladores
{
    public interface IEliminarUnidadVentaControlador
    {
        Task<UnidadVentaEliminarEnvoltorio> EliminarUnidadVenta(int idUnidadVenta);
    }
}