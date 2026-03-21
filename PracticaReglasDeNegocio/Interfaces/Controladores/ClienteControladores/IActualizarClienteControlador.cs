using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.ClienteControladores
{
    //clase que define un contrato para un controlador que se encarga de actualizar clientes
    public interface  IActualizarClienteControlador
    {
        Task<ActualizarClienteEnvoltorio> ActualizarCliente(ActualizarClienteSolicitud actualizarClienteSolicitud);
        //define un método asíncrono (task) que recibe un actualizarClienteSolicitud con los datos del cliente y devuelve un envoltorio con la respuesta
       //ActualizarCliente metodo que se va a encargar de actualizar el cliente 
    }
}
