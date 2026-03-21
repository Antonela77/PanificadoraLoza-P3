using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaControladores.PedidoControladores
{
    public class ObtenerTodosPedidoControlador : IObtenerTodosPedidosControlador
    {
        private readonly IObtenerTodosPedidoPuertoDeSalida _presentador;
        private readonly IObtenerTodosPedidoPuertoDeEntrada _obtenertodospedidopuertodeentrada;

        public ObtenerTodosPedidoControlador(IObtenerTodosPedidoPuertoDeEntrada obtenertodospedidopuertodeentrada, IObtenerTodosPedidoPuertoDeSalida presentador)
        {
            _obtenertodospedidopuertodeentrada = obtenertodospedidopuertodeentrada;
            _presentador = presentador;
        }

        public async Task<ObtenerTodosPedidoEnvoltorio> ObtenerTodosPedido()
        {
            await _obtenertodospedidopuertodeentrada.Manejar();
            return _presentador.PedidosObtenidos;
        }
    }
}
