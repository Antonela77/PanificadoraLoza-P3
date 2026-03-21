using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida
{
    public interface IObtenerTodosClientesPuertoDeSalida
    {
        ObtenerTodosClientesEnvoltorio ClientesObtenidos { get; }
        Task Manejar(ObtenerTodosClientesEnvoltorio obtenerTodosClientesEnvoltorio);
    }
}
//obtenerTodosClientesEnvoltorio tiene una lista con todos los clientes obtenidos 
