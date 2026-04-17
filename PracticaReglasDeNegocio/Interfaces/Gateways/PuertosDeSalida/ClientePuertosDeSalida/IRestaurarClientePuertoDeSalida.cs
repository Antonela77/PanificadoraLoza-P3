using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida
{
    public interface IRestaurarClientePuertoDeSalida
    {
        Task Manejar(RestaurarClienteEnvoltorio envoltorio);
        RestaurarClienteEnvoltorio ClienteRestaurado { get; }
    }
}
