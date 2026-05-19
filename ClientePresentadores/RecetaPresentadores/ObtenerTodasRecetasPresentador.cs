using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaPresentadores.RecetaPresentadores
{
    public class ObtenerTodasRecetasPresentador : IObtenerTodasRecetasPuertoDeSalida
    {
        public ObtenerTodasRecetasEnvoltorio RecetasObtenidas { get; private set; }

        public ObtenerTodasRecetasPresentador()
        {
            RecetasObtenidas = new ObtenerTodasRecetasEnvoltorio();
        }

        public Task Manejar(ObtenerTodasRecetasEnvoltorio envoltorio)
        {
            RecetasObtenidas = envoltorio;
            return Task.CompletedTask;
        }
    }
}