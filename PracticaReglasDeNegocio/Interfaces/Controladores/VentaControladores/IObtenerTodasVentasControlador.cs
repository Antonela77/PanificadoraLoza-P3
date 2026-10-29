using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.VentaControladores
{
    public interface IObtenerTodasVentasControlador
    {
        Task<ObtenerTodasVentasEnvoltorio> ObtenerTodasVentas();
    }
}
