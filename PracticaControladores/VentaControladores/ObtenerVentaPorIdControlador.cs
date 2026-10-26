using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.VentaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;

namespace PracticaControladores.VentaControladores
{
    public class ObtenerVentaPorIdControlador : IObtenerVentaPorIdControlador
    {
        private readonly IObtenerVentaPorIdPuertoDeEntrada _puertoDeEntrada;
        private readonly IObtenerVentaPorIdPuertoDeSalida _presentador;

        public ObtenerVentaPorIdControlador(IObtenerVentaPorIdPuertoDeEntrada puertoDeEntrada, IObtenerVentaPorIdPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ObtenerVentaPorIdEnvoltorio> ObtenerVentaPorId(int idVenta)
        {
            await _puertoDeEntrada.Manejar(idVenta);
            return _presentador.VentaObtenida;
        }
    }
}
