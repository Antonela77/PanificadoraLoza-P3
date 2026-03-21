using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada
{
    public interface IEliminarTipoProductoPuertoDeEntrada
    {
        Task Manejar(int idTipoProductoAEliminar);
    }
}
