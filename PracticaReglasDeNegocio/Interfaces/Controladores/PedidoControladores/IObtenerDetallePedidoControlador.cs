using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores
{
    public interface IObtenerDetallePedidoControlador
    {
        Task<ObtenerDetalleEnvoltorio> ObtenerDetallePedido(int IdPedido);
    }
}
