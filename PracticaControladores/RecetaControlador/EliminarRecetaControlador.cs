using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaControladores.RecetaControladores
{
    public class EliminarRecetaControlador : IEliminarRecetaControlador
    {
        private readonly IEliminarRecetaPuertoDeEntrada _puertoDeEntrada;
        private readonly IEliminarRecetaPuertoDeSalida _presentador;

        public EliminarRecetaControlador(IEliminarRecetaPuertoDeEntrada puertoDeEntrada, IEliminarRecetaPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<EliminarRecetaEnvoltorio> EliminarReceta(int idReceta)
        {
            await _puertoDeEntrada.Manejar(idReceta);
            return _presentador.RecetaEliminada;
        }
    }
}