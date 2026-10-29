using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaPresentadores.RecetaPresentadores
{
    public class CrearRecetaPresentador : ICrearRecetaPuertoDeSalida
    {
        public CrearRecetaEnvoltorio RecetaCreada { get; private set; }

        public CrearRecetaPresentador()
        {
            RecetaCreada = new CrearRecetaEnvoltorio();
        }

        public Task Manejar(CrearRecetaEnvoltorio envoltorio)
        {
            RecetaCreada = envoltorio;
            return Task.CompletedTask;
        }
    }
}