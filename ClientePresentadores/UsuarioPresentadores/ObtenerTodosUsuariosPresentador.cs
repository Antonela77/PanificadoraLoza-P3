using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

namespace PracticaPresentadores.UsuarioPresentadores
{
    public class ObtenerTodosUsuariosPresentador : IObtenerTodosUsuariosPuertoDeSalida
    {
        public ObtenerTodosUsuariosEnvoltorio UsuariosObtenidos { get; private set; }

        public Task Manejar(ObtenerTodosUsuariosEnvoltorio envoltorio)
        {
            UsuariosObtenidos = envoltorio;
            return Task.CompletedTask;
        }
    }
}