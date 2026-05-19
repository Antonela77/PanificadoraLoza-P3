using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.IngredienteControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaControladores.IngredienteControladores
{
    public class EliminarIngredienteControlador : IEliminarIngredienteControlador
    {
        private readonly IEliminarIngredientePuertoDeEntrada _puertoDeEntrada;
        private readonly IEliminarIngredientePuertoDeSalida _presentador;

        public EliminarIngredienteControlador(IEliminarIngredientePuertoDeEntrada puertoDeEntrada, IEliminarIngredientePuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<EliminarIngredienteEnvoltorio> EliminarIngrediente(int idIngrediente)
        {
            await _puertoDeEntrada.Manejar(idIngrediente);
            return _presentador.IngredienteEliminado;
        }
    }
}