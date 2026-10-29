using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.IngredienteControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaControladores.IngredienteControladores
{
    public class ActualizarIngredienteControlador : IActualizarIngredienteControlador
    {
        private readonly IActualizarIngredientePuertoDeEntrada _puertoDeEntrada;
        private readonly IActualizarIngredientePuertoDeSalida _presentador;

        public ActualizarIngredienteControlador(IActualizarIngredientePuertoDeEntrada puertoDeEntrada, IActualizarIngredientePuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ActualizarIngredienteEnvoltorio> ActualizarIngrediente(ActualizarIngredienteSolicitudDTO solicitud)
        {
            await _puertoDeEntrada.Manejar(solicitud);
            return _presentador.IngredienteActualizado;
        }
    }
}