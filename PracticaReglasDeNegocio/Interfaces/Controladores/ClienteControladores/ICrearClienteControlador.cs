using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.ClienteControladores
{
    
    public interface ICrearClienteControlador
    {
        Task<CrearClienteEnvoltorio> CrearCliente(CrearClienteSolicitudDTO crearClienteSolicitud);
        //define un método asíncrono (task) que recibe un dto con los datos y devuelve un envoltorio con la respuesta
        
    }
}
