using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada
{
    public interface IObtenerPedidoPorIdPuertoDeEntrada
    {
        Task Manejar(int idPedidoPorId);
    }
}
