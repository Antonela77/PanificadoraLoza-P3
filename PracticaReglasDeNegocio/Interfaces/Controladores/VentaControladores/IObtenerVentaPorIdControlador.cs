using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.VentaControladores
{
    public interface IObtenerVentaPorIdControlador
    {
        Task<ObtenerVentaPorIdEnvoltorio> ObtenerVentaPorId(int idVenta);
    }
}
