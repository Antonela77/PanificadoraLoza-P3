using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

namespace PracticaPresentadores.UsuarioPresentadores
{
    public class LoginPresentador : ILoginPuertoDeSalida
    {
        public LoginEnvoltorio LoginRealizado { get; private set; }

        public Task Manejar(LoginEnvoltorio envoltorio)
        {
            LoginRealizado = envoltorio;
            return Task.CompletedTask;
        }
    }
}