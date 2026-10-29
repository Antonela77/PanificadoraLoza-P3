using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;

namespace PracticaPresentadores.VentaPresentadores
{
    public class CrearVentaPresentador : ICrearVentaPuertoDeSalida
    {
        public CrearVentaEnvoltorio VentaCreada { get; private set; } = new();

        public Task Manejar(CrearVentaEnvoltorio envoltorio)
        {
            VentaCreada = envoltorio;
            return Task.CompletedTask;
        }
    }
}
