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
    public class ObtenerPedidoPorIdPresentador : IObtenerPedidoPorIdPuertoDeSalida
    {
        public ObtenerPedidoPorIdEnvoltorio PedidoObtenido { get; private set; }

        public ObtenerPedidoPorIdPresentador()
        {
            PedidoObtenido = new ObtenerPedidoPorIdEnvoltorio();
        }


        public Task Manejar(ObtenerPedidoPorIdEnvoltorio pedidoObtenidoEnvoltorio)
        {
            PedidoObtenido = pedidoObtenidoEnvoltorio;
            return Task.CompletedTask;
        }
    }
}
