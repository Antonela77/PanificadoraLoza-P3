using PracticaReglasDeNegocio.DTOs.UsuarioDTO;
using PracticaReglasDeNegocio.DTOs.UsuarioDTOs;
using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.UsuarioControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

namespace PracticaControladores.UsuarioControladores
{
    public class LoginControlador : ILoginControlador
    {
        private readonly ILoginPuertoDeEntrada _puertoDeEntrada;
        private readonly ILoginPuertoDeSalida _presentador;

        public LoginControlador(ILoginPuertoDeEntrada puertoDeEntrada, ILoginPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<LoginEnvoltorio> Login(LoginSolicitudDTO loginSolicitud)
        {
            await _puertoDeEntrada.Manejar(loginSolicitud);
            return _presentador.LoginRealizado;
        }
    }
}