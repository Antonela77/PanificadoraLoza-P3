using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaControladores.RecetaControladores
{
    public class ObtenerRecetaPorIdControlador : IObtenerRecetaPorIdControlador
    {
        private readonly IObtenerRecetaPorIdPuertoDeEntrada _puertoDeEntrada;
        private readonly IObtenerRecetaPorIdPuertoDeSalida _presentador;

        public ObtenerRecetaPorIdControlador(IObtenerRecetaPorIdPuertoDeEntrada puertoDeEntrada, IObtenerRecetaPorIdPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ObtenerRecetaPorIdEnvoltorio> ObtenerRecetaPorId(int idReceta)
        {
            await _puertoDeEntrada.Manejar(idReceta);
            return _presentador.RecetaObtenida;
        }
    }
}