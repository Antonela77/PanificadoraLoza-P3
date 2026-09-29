using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.UnidadVentaControladores
{
    public interface IObtenerUnidadesVentaControlador
    {
        Task<UnidadVentaObtenerEnvoltorio> ObtenerUnidadesVenta(int idTipoProducto);
    }
}