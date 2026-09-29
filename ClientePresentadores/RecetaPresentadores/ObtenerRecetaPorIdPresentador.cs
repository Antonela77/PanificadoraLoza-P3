using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaPresentadores.RecetaPresentadores
{
    public class ObtenerRecetaPorIdPresentador : IObtenerRecetaPorIdPuertoDeSalida
    {
        public ObtenerRecetaPorIdEnvoltorio RecetaObtenida { get; private set; }

        public ObtenerRecetaPorIdPresentador()
        {
            RecetaObtenida = new ObtenerRecetaPorIdEnvoltorio();
        }

        public Task Manejar(ObtenerRecetaPorIdEnvoltorio envoltorio)
        {
            RecetaObtenida = envoltorio;
            return Task.CompletedTask;
        }
    }
}