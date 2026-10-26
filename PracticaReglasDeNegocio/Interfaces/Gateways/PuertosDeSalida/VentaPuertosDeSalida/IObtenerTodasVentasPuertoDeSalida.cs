using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida
{
    public interface IObtenerTodasVentasPuertoDeSalida
    {
        ObtenerTodasVentasEnvoltorio VentasObtenidas { get; }
        Task Manejar(ObtenerTodasVentasEnvoltorio envoltorio);
    }
}
