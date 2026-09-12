using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

namespace PracticaPresentadores.UsuarioPresentadores
{
    public class BorrarUsuarioPresentador : IBorrarUsuarioPuertoDeSalida
    {
        public BorrarUsuarioEnvoltorio UsuarioBorrado { get; private set; }

        public Task Manejar(BorrarUsuarioEnvoltorio envoltorio)
        {
            UsuarioBorrado = envoltorio;
            return Task.CompletedTask;
        }
    }
}