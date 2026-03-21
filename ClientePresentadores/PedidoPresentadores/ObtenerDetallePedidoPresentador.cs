using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaPresentadores.PedidoPresentadores
{
    public class ObtenerDetallePedidoPresentador : IObtenerDetallePedidoPuertoDeSalida
    {
        public ObtenerDetalleEnvoltorio DetalleObtenido { get; private set; }

        public ObtenerDetallePedidoPresentador()
        {
            DetalleObtenido = new ObtenerDetalleEnvoltorio();
        }


        public Task Manejar(ObtenerDetalleEnvoltorio detalleObtenidoEnvoltorio)
        {
            DetalleObtenido = detalleObtenidoEnvoltorio;
            return Task.CompletedTask;
        }
    }
}
