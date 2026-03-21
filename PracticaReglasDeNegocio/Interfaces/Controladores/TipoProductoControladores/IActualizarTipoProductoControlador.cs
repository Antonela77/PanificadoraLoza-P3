using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores
{
    public interface IActualizarTipoProductoControlador
    {
        Task<ActualizarTipoProductoEnvoltorio> ActualizarTipoProducto(ActualizarTipoProductoSolicitud actualizarTipoProductoSolicitud);
        //define un método asíncrono (task) que recibe un actualizarTipoProductoSolicitud con los datos del tipo de producto y devuelve un envoltorio con la respuesta
        //ActualizarTipoProducto metodo que se va a encargar de actualizar el tipo de producto
    }
}
