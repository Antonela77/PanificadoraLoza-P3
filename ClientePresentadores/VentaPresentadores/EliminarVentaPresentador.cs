using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;

namespace PracticaPresentadores.VentaPresentadores
{
    public class EliminarVentaPresentador : IEliminarVentaPuertoDeSalida
    {
        public EliminarVentaEnvoltorio VentaEliminada { get; private set; } = new();

        public Task Manejar(EliminarVentaEnvoltorio envoltorio)
        {
            VentaEliminada = envoltorio;
            return Task.CompletedTask;
        }
    }
}
