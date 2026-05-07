using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida;

namespace PracticaPresentadores.UnidadVentaPresentadores
{
    public class ObtenerUnidadesVentaPresentador : IObtenerUnidadesVentaPuertoDeSalida
    {
        public UnidadVentaObtenerEnvoltorio UnidadesObtenidas { get; private set; } = new();

        public Task Manejar(UnidadVentaObtenerEnvoltorio envoltorio)
        {
            UnidadesObtenidas = envoltorio;
            return Task.CompletedTask;
        }
    }
}