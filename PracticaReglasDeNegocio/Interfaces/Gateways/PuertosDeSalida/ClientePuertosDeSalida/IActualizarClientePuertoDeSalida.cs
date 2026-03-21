using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida
{
    public interface IActualizarClientePuertoDeSalida
    {
        ActualizarClienteEnvoltorio ClienteActualizado { get; }
        Task Manejar(ActualizarClienteEnvoltorio actualizarClienteEnvoltorio);

        //este metodo se usa para manejar la salida o respuesta despues de actualizar la info de un cliente
        //recibe un objeto ActualizarClienteEnvoltorio que contiene el Id del cliente actualizado y un mensaje de éxito o error
    }
}
