using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida;

namespace PracticaPresentadores.UnidadVentaPresentadores
{
    public class CrearUnidadVentaPresentador : ICrearUnidadVentaPuertoDeSalida
    {
        public UnidadVentaCrearEnvoltorio UnidadCreada { get; private set; } = new();

        public Task Manejar(UnidadVentaCrearEnvoltorio envoltorio)
        {
            UnidadCreada = envoltorio;
            return Task.CompletedTask;
        }
    }
}