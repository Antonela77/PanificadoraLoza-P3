using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.ClienteControladores;
using PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;

namespace PracticaControladores.PedidoControladores
{
    public class ObtenerPorIdPedidoControlador : IObtenerPedidoPorIdControlador
    {
        private readonly IObtenerPedidoPorIdPuertoDeEntrada _obtenerPedidoPorIdPuertoDeEntrada;
        private readonly IObtenerPedidoPorIdPuertoDeSalida _presentador;

        public ObtenerPorIdPedidoControlador(IObtenerPedidoPorIdPuertoDeEntrada obtenerPedidoPorIdPuertoDeEntrada, IObtenerPedidoPorIdPuertoDeSalida presentador)
        {
            _obtenerPedidoPorIdPuertoDeEntrada = obtenerPedidoPorIdPuertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ObtenerPedidoPorIdEnvoltorio> ObtenerPedidoPorId(int IdPedido)
        {
            await _obtenerPedidoPorIdPuertoDeEntrada.Manejar(IdPedido);
            return _presentador.PedidoObtenido;
        }
    }
}
