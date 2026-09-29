using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida;

namespace PracticaPresentadores.UnidadVentaPresentadores
{
    public class ActualizarUnidadVentaPresentador : IActualizarUnidadVentaPuertoDeSalida
    {
        public UnidadVentaActualizarEnvoltorio UnidadActualizada { get; private set; } = new();

        public Task Manejar(UnidadVentaActualizarEnvoltorio envoltorio)
        {
            UnidadActualizada = envoltorio;
            return Task.CompletedTask;
        }
    }
}
