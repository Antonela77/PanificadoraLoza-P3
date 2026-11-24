using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.ClienteControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PracticaControladores.ClienteControladores
{
    //esta clase implementa la interfaz IObtenerTodosClientesControlador
    public class ObtenerTodosClientesControlador : IObtenerTodosClientesControlador
    {
        
        private readonly IObtenerTodosClientesPuertoDeSalida _presentador;
        private readonly IObtenerTodosClientesPuertoDeEntrada _obtenertodosclientespuertodeentrada;

        public ObtenerTodosClientesControlador(IObtenerTodosClientesPuertoDeEntrada obtenertodosclientespuertodeentrada, IObtenerTodosClientesPuertoDeSalida presentador)
        {
            _obtenertodosclientespuertodeentrada = obtenertodosclientespuertodeentrada;
            _presentador= presentador;
        }

        public async Task<ObtenerTodosClientesEnvoltorio> ObtenerTodosClientes(bool soloEliminados = false)
        {
            await _obtenertodosclientespuertodeentrada.Manejar(soloEliminados);
            return _presentador.ClientesObtenidos;
        }


    }
}
