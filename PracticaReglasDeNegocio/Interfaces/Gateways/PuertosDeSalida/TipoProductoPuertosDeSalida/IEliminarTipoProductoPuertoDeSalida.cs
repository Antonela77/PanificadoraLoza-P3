using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida
{
    public interface IEliminarTipoProductoPuertoDeSalida
    {
        EliminarTipoProductoEnvoltorio TipoProductoEliminado { get; } // propiedad que devuelve el envoltorio con la respuesta del caso de uso
        Task Manejar(EliminarTipoProductoEnvoltorio eliminarTipoProductoEnvoltorio);
        // maneja la respuesta o salida después de eliminar un tipo de producto 
    }
}
