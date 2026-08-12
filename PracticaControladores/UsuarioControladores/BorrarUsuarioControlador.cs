using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.UsuarioControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

namespace PracticaControladores.UsuarioControladores
{
    public class BorrarUsuarioControlador : IBorrarUsuarioControlador
    {
        private readonly IBorrarUsuarioPuertoDeEntrada _puertoDeEntrada;
        private readonly IBorrarUsuarioPuertoDeSalida _presentador;

        public BorrarUsuarioControlador(IBorrarUsuarioPuertoDeEntrada puertoDeEntrada, IBorrarUsuarioPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<BorrarUsuarioEnvoltorio> BorrarUsuario(int idUsuario)
        {
            await _puertoDeEntrada.Manejar(idUsuario);
            return _presentador.UsuarioBorrado;
        }
    }
}