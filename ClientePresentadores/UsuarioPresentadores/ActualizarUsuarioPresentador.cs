using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

namespace PracticaPresentadores.UsuarioPresentadores
{
    public class ActualizarUsuarioPresentador : IActualizarUsuarioPuertoDeSalida
    {
        public ActualizarUsuarioEnvoltorio UsuarioActualizado { get; private set; }

        public Task Manejar(ActualizarUsuarioEnvoltorio envoltorio)
        {
            UsuarioActualizado = envoltorio;
            return Task.CompletedTask;
        }
    }
}