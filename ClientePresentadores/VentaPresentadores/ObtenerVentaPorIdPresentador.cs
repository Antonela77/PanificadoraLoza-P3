using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;

namespace PracticaPresentadores.VentaPresentadores
{
    public class ObtenerVentaPorIdPresentador : IObtenerVentaPorIdPuertoDeSalida
    {
        public ObtenerVentaPorIdEnvoltorio VentaObtenida { get; private set; } = new();

        public Task Manejar(ObtenerVentaPorIdEnvoltorio envoltorio)
        {
            VentaObtenida = envoltorio;
            return Task.CompletedTask;
        }
    }
}
