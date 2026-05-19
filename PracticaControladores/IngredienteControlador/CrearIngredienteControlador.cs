using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.IngredienteControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaControladores.IngredienteControladores
{
    public class CrearIngredienteControlador : ICrearIngredienteControlador
    {
        private readonly ICrearIngredientePuertoDeEntrada _puertoDeEntrada;
        private readonly ICrearIngredientePuertoDeSalida _presentador;

        public CrearIngredienteControlador(ICrearIngredientePuertoDeEntrada puertoDeEntrada, ICrearIngredientePuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<CrearIngredienteEnvoltorio> CrearIngrediente(CrearIngredienteSolicitudDTO solicitud)
        {
            await _puertoDeEntrada.Manejar(solicitud);
            return _presentador.IngredienteCreado;
        }
    }
}