using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

namespace PracticaPresentadores.UsuarioPresentadores
{
    public class ObtenerUsuarioPorIdPresentador : IObtenerUsuarioPorIdPuertoDeSalida
    {
        public ObtenerUsuarioPorIdEnvoltorio UsuarioObtenido { get; private set; }

        public Task Manejar(ObtenerUsuarioPorIdEnvoltorio envoltorio)
        {
            UsuarioObtenido = envoltorio;
            return Task.CompletedTask;
        }
    }
}