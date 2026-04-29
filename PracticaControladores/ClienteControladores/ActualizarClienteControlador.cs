using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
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
    public class ActualizarClienteControlador : IActualizarClienteControlador
    {
        private readonly IActualizarClientePuertoDeEntrada _actualizarclientepuertodeentrada;
        private readonly IActualizarClientePuertoDeSalida _presentador;
        public ActualizarClienteControlador(IActualizarClientePuertoDeEntrada actualizarclientepuertodeentrada,IActualizarClientePuertoDeSalida presentador)
        {
            _actualizarclientepuertodeentrada = actualizarclientepuertodeentrada;
            _presentador = presentador;
        }


        public async Task<ActualizarClienteEnvoltorio> ActualizarCliente(ActualizarClienteSolicitud actualizarClienteSolicitud)
        {
            await _actualizarclientepuertodeentrada.Manejar(actualizarClienteSolicitud);
            return _presentador.ClienteActualizado;
        }
    }
}
