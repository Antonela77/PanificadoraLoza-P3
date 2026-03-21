using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida
{
    public interface IActualizarTipoProductoPuertoDeSalida
    {
        ActualizarTipoProductoEnvoltorio TipoProductoActualizado { get; }
        Task Manejar(ActualizarTipoProductoEnvoltorio actualizarTipoProductoEnvoltorio);

        //este metodo se usa para manejar la salida o respuesta despues de actualizar la info de un tipo de producto
        //recibe un objeto ActualizarTipoProductoEnvoltorio que contiene el Id del tipo de producto actualizado y un mensaje de éxito o error
    }
}
