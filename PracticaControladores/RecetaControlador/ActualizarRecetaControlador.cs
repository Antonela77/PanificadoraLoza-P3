using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaControladores.RecetaControladores
{
    public class ActualizarRecetaControlador : IActualizarRecetaControlador
    {
        private readonly IActualizarRecetaPuertoDeEntrada _puertoDeEntrada;
        private readonly IActualizarRecetaPuertoDeSalida _presentador;

        public ActualizarRecetaControlador(IActualizarRecetaPuertoDeEntrada puertoDeEntrada, IActualizarRecetaPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ActualizarRecetaEnvoltorio> ActualizarReceta(ActualizarRecetaSolicitudDTO solicitud)
        {
            await _puertoDeEntrada.Manejar(solicitud);
            return _presentador.RecetaActualizada;
        }
    }
}