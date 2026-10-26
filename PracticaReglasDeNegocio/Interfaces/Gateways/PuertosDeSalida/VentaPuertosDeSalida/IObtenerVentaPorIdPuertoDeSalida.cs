using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida
{
    public interface IObtenerVentaPorIdPuertoDeSalida
    {
        ObtenerVentaPorIdEnvoltorio VentaObtenida { get; }
        Task Manejar(ObtenerVentaPorIdEnvoltorio envoltorio);
    }
}
