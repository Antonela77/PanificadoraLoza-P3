using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;

namespace PracticaPresentadores.VentaPresentadores
{
    public class ObtenerTodasVentasPresentador : IObtenerTodasVentasPuertoDeSalida
    {
        public ObtenerTodasVentasEnvoltorio VentasObtenidas { get; private set; } = new();

        public Task Manejar(ObtenerTodasVentasEnvoltorio envoltorio)
        {
            VentasObtenidas = envoltorio;
            return Task.CompletedTask;
        }
    }
}
