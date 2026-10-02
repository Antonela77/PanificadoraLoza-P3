using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

namespace PracticaPresentadores.UsuarioPresentadores
{
    public class CrearUsuarioPresentador : ICrearUsuarioPuertoDeSalida
    {
        public CrearUsuarioEnvoltorio UsuarioCreado { get; private set; }

        public Task Manejar(CrearUsuarioEnvoltorio envoltorio)
        {
            UsuarioCreado = envoltorio;
            return Task.CompletedTask;
        }
    }
}