using PracticaReglasDeNegocio.DTOs.UsuarioDTO;
using PracticaReglasDeNegocio.DTOs.UsuarioDTOs;
using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.UsuarioControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

namespace PracticaControladores.UsuarioControladores
{
    public class CrearUsuarioControlador : ICrearUsuarioControlador
    {
        private readonly ICrearUsuarioPuertoDeEntrada _puertoDeEntrada;
        private readonly ICrearUsuarioPuertoDeSalida _presentador;

        public CrearUsuarioControlador(ICrearUsuarioPuertoDeEntrada puertoDeEntrada, ICrearUsuarioPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<CrearUsuarioEnvoltorio> CrearUsuario(CrearUsuarioSolicitudDTO crearUsuarioSolicitud)
        {
            await _puertoDeEntrada.Manejar(crearUsuarioSolicitud);
            return _presentador.UsuarioCreado;
        }
    }
}