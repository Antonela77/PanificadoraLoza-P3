using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaPresentadores.PedidoPresentadores
{
    public class ObtenerTodosPedidoPresentador : IObtenerTodosPedidoPuertoDeSalida
    {
        public ObtenerTodosPedidoEnvoltorio PedidosObtenidos { get; private set; }


        public ObtenerTodosPedidoPresentador()
        {
            PedidosObtenidos = new ObtenerTodosPedidoEnvoltorio();
        }

        public Task Manejar(ObtenerTodosPedidoEnvoltorio pedidosObtenidosEnvoltorio)
        {
            PedidosObtenidos = pedidosObtenidosEnvoltorio;
            return Task.CompletedTask;
        }
    }
}
