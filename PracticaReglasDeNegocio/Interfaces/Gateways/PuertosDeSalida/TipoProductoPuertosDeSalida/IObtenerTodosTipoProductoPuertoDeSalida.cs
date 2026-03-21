using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida
{
    public interface IObtenerTodosTipoProductoPuertoDeSalida
    {
        ObtenerTodosTipoProductoEnvoltorio TiposObtenidos { get; }
        Task Manejar(ObtenerTodosTipoProductoEnvoltorio obtenerTodosTipoProductoEnvoltorio);
        //recibe una lista con los tipos de producto obtenidos
    }
}
