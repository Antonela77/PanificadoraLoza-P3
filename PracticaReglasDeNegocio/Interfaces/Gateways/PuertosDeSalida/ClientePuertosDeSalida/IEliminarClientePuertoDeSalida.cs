using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida
{
    public interface IEliminarClientePuertoDeSalida
    {
        BorrarClienteEnvoltorio ClienteEliminado { get; } // propiedad que devuelve el envoltorio con la respuesta del caso de uso
        Task Manejar(BorrarClienteEnvoltorio borrarClienteEnvoltorio);
    }
}
// maneja la respuesta o salida después de eliminar un cliente 
//recibe un objeto BorrarClienteEnvoltorio que contiene el Id de cliente eliminado y un mensaje de éxito o error
//Cuando creo una instancia de la clase y la paso al método, esa instancia es el objeto