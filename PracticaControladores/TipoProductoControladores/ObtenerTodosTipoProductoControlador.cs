using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaControladores.TipoProductoControladores
{
    public class ObtenerTodosTipoProductoControlador : IObtenerTodosTipoProductoControlador
    {
        private readonly IObtenerTodosTipoProductoPuertoDeSalida _presentador;
        private readonly IObtenerTodosTipoProductoPuertoDeEntrada _obtenertodostipoproductopuertodeentrada;

        public ObtenerTodosTipoProductoControlador(IObtenerTodosTipoProductoPuertoDeEntrada obtenertodostipoproductopuertodeentrada, IObtenerTodosTipoProductoPuertoDeSalida presentador)
        {
            _obtenertodostipoproductopuertodeentrada = obtenertodostipoproductopuertodeentrada  ;
            _presentador = presentador;
        }

        public async Task<ObtenerTodosTipoProductoEnvoltorio> ObtenerTodosTipoProducto()
        {
            await _obtenertodostipoproductopuertodeentrada.Manejar();
            return _presentador.TiposObtenidos;
        }
    }
}
