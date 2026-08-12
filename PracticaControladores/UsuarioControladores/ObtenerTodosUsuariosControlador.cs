using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.UsuarioControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

namespace PracticaControladores.UsuarioControladores
{
    public class ObtenerTodosUsuariosControlador : IObtenerTodosUsuariosControlador
    {
        private readonly IObtenerTodosUsuariosPuertoDeEntrada _puertoDeEntrada;
        private readonly IObtenerTodosUsuariosPuertoDeSalida _presentador;

        public ObtenerTodosUsuariosControlador(IObtenerTodosUsuariosPuertoDeEntrada puertoDeEntrada, IObtenerTodosUsuariosPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ObtenerTodosUsuariosEnvoltorio> ObtenerTodosUsuarios()
        {
            await _puertoDeEntrada.Manejar();
            return _presentador.UsuariosObtenidos;
        }
    }
}