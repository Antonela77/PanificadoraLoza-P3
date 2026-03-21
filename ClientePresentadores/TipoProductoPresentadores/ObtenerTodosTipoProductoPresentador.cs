using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaPresentadores.TipoProductoPresentadores
{
    public class ObtenerTodosTipoProductoPresentador : IObtenerTodosTipoProductoPuertoDeSalida
    {
        public ObtenerTodosTipoProductoEnvoltorio TiposObtenidos { get; private set; }


        public ObtenerTodosTipoProductoPresentador()
        {
            TiposObtenidos = new ObtenerTodosTipoProductoEnvoltorio();
        }

        public Task Manejar(ObtenerTodosTipoProductoEnvoltorio tiposObtenidosEnvoltorio)
        {
            TiposObtenidos = tiposObtenidosEnvoltorio;
            return Task.CompletedTask;
        }
    }
}
