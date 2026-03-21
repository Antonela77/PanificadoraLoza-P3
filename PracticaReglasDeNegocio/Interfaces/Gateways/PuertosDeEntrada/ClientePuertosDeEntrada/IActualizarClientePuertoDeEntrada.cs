using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada
{
    public interface IActualizarClientePuertoDeEntrada
    {
        Task Manejar (ActualizarClienteSolicitud solicitudActualizarCliente); // Este método se encargará de manejar la actualización de un cliente
        // y recibe un objeto solicitudActualizarCliente que contiene los datos necesarios
        // para actualizar el cliente.
    }
}
