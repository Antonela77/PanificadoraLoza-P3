using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida
{
    public interface ICrearTipoProductoPuertoDeSalida
    {
        CrearTipoProductoEnvoltorio TipoProductoCreado { get; }// propiedad que devuelve el envoltorio con la respuesta del caso de uso
        Task Manejar(CrearTipoProductoEnvoltorio crearTipoProductoEnvoltorio);//
    }
}
