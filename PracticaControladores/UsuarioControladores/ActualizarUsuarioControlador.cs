using PracticaReglasDeNegocio.DTOs.UsuarioDTO;
using PracticaReglasDeNegocio.DTOs.UsuarioDTOs;
using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.UsuarioControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

namespace PracticaControladores.UsuarioControladores
{
    public class ActualizarUsuarioControlador : IActualizarUsuarioControlador
    {
        private readonly IActualizarUsuarioPuertoDeEntrada _puertoDeEntrada;
        private readonly IActualizarUsuarioPuertoDeSalida _presentador;

        public ActualizarUsuarioControlador(IActualizarUsuarioPuertoDeEntrada puertoDeEntrada, IActualizarUsuarioPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ActualizarUsuarioEnvoltorio> ActualizarUsuario(ActualizarUsuarioSolicitudDTO actualizarUsuarioSolicitud)
        {
            await _puertoDeEntrada.Manejar(actualizarUsuarioSolicitud);
            return _presentador.UsuarioActualizado;
        }
    }
}