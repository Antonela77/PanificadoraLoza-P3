using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;

namespace PracticaControladores.PedidoControladores
{
    public class ObtenerDetallePedidoControlador : IObtenerDetallePedidoControlador
    {
        private readonly IObtenerDetallePedidoPuertoDeEntrada _obtenerDetallePuertoDeEntrada;
        private readonly IObtenerDetallePedidoPuertoDeSalida _presentador;

        public ObtenerDetallePedidoControlador(IObtenerDetallePedidoPuertoDeEntrada obtenerDetallePuertoDeEntrada, IObtenerDetallePedidoPuertoDeSalida presentador)
        {
            _obtenerDetallePuertoDeEntrada = obtenerDetallePuertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ObtenerDetalleEnvoltorio> ObtenerDetallePedido(int IdPedido)
        {
            await _obtenerDetallePuertoDeEntrada.Manejar(IdPedido);
            return _presentador.DetalleObtenido;
        }
    }
}
