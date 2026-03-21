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
    public class EliminarPedidoPresentador : IEliminarPedidoPuertoDeSalida
    {
        public EliminarPedidoEnvoltorio PedidoEliminado { get; private set; }

        public EliminarPedidoPresentador()
        {
            PedidoEliminado = new EliminarPedidoEnvoltorio();
        }
        public Task Manejar(EliminarPedidoEnvoltorio eliminarPedidoEnvoltorio)

        {

            PedidoEliminado = eliminarPedidoEnvoltorio;
            return Task.CompletedTask;
        }
    }
}
