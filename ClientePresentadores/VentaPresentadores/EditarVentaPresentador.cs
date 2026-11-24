using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;

namespace PracticaPresentadores.VentaPresentadores
{
    public class EditarVentaPresentador : IEditarVentaPuertoDeSalida
    {
        public EditarVentaEnvoltorio VentaEditada { get; private set; } = new();

        public Task Manejar(EditarVentaEnvoltorio envoltorio)
        {
            VentaEditada = envoltorio;
            return Task.CompletedTask;
        }
    }
}
