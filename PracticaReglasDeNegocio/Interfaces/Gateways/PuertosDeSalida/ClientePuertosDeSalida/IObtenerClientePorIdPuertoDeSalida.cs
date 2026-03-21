using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida
{
    public interface IObtenerClientePorIdPuertoDeSalida
    {
        ObtenerClientePorIdEnvoltorio ClienteObtenido { get; }
        Task Manejar(ObtenerClientePorIdEnvoltorio obtenerClientePorIdEnvoltorio);
        //este puerto se usará para manejar la salida o respuesta después de recuperar la información de un cliente específico
        //el parametro obtenerClientePorIdEnvoltorio contiene los detalles del cliente recuperado por su Id
    }
}

