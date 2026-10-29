using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.VentaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;

namespace PracticaControladores.VentaControladores
{
    public class ObtenerTodasVentasControlador : IObtenerTodasVentasControlador
    {
        private readonly IObtenerTodasVentasPuertoDeEntrada _puertoDeEntrada;
        private readonly IObtenerTodasVentasPuertoDeSalida _presentador;

        public ObtenerTodasVentasControlador(IObtenerTodasVentasPuertoDeEntrada puertoDeEntrada, IObtenerTodasVentasPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ObtenerTodasVentasEnvoltorio> ObtenerTodasVentas()
        {
            await _puertoDeEntrada.Manejar();
            return _presentador.VentasObtenidas;
        }
    }
}
