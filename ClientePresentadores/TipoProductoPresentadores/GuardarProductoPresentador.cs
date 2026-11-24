using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;

namespace PracticaPresentadores.TipoProductoPresentadores
{
    public class GuardarProductoPresentador : IGuardarProductoPuertoDeSalida
    {
        public GuardarProductoEnvoltorio ProductoGuardado { get; private set; } = new();

        public Task Manejar(GuardarProductoEnvoltorio envoltorio)
        {
            ProductoGuardado = envoltorio;
            return Task.CompletedTask;
        }
    }
}
