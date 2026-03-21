using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida
{
    public interface IObtenerTipoProductoPorIdPuertoDeSalida
    {
        ObtenerTipoProductoPorIdEnvoltorio TipoProductoObtenido { get; }
        Task Manejar(ObtenerTipoProductoPorIdEnvoltorio obtenerTipoProductoPorIdEnvoltorio);
        //este puerto se usará para manejar la salida o respuesta después de recuperar la información de un tipo de producto específico
        //el parametro obtenerTipoProductoPorIdEnvoltorio contiene los detalles del tipo de producto recuperado por su Id
    }
}
