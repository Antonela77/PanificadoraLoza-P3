using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.UsuarioControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

namespace PracticaControladores.UsuarioControladores
{
    public class ObtenerUsuarioPorIdControlador : IObtenerUsuarioPorIdControlador
    {
        private readonly IObtenerUsuarioPorIdPuertoDeEntrada _puertoDeEntrada;
        private readonly IObtenerUsuarioPorIdPuertoDeSalida _presentador;

        public ObtenerUsuarioPorIdControlador(IObtenerUsuarioPorIdPuertoDeEntrada puertoDeEntrada, IObtenerUsuarioPorIdPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ObtenerUsuarioPorIdEnvoltorio> ObtenerUsuarioPorId(int idUsuario)
        {
            await _puertoDeEntrada.Manejar(idUsuario);
            return _presentador.UsuarioObtenido;
        }
    }
}