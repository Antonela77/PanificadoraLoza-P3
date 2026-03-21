using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.ClienteControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaControladores.ClienteControladores
{
    public class EliminarClienteControlador : IEliminarClienteControlador
    {
        readonly IEliminarClientePuertoDeEntrada _eliminarclientepuertodeentrada;
        readonly IEliminarClientePuertoDeSalida _presentador;

        public EliminarClienteControlador(IEliminarClientePuertoDeEntrada eliminarclientepuertodeentrada, IEliminarClientePuertoDeSalida presentador)
        {
            _eliminarclientepuertodeentrada = eliminarclientepuertodeentrada;
            _presentador = presentador;
        } 

        public async Task<BorrarClienteEnvoltorio> EliminarCliente(int IdCliente)
        {
            await _eliminarclientepuertodeentrada.Manejar(IdCliente);
            return _presentador.ClienteEliminado;
        }
    }
}
