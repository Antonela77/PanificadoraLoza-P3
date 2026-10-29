using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaControladores.RecetaControladores
{
    public class ObtenerTodasRecetasControlador : IObtenerTodasRecetasControlador
    {
        private readonly IObtenerTodasRecetasPuertoDeEntrada _puertoDeEntrada;
        private readonly IObtenerTodasRecetasPuertoDeSalida _presentador;

        public ObtenerTodasRecetasControlador(IObtenerTodasRecetasPuertoDeEntrada puertoDeEntrada, IObtenerTodasRecetasPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ObtenerTodasRecetasEnvoltorio> ObtenerTodasRecetas()
        {
            await _puertoDeEntrada.Manejar();
            return _presentador.RecetasObtenidas;
        }
    }
}