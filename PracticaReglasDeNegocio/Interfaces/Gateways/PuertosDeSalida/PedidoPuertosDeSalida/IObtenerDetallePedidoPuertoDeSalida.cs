using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida
{
    public interface IObtenerDetallePedidoPuertoDeSalida
    {
        ObtenerDetalleEnvoltorio DetalleObtenido { get; }
        Task Manejar(ObtenerDetalleEnvoltorio obtenerDetalleEnvoltorio);
    }
}
