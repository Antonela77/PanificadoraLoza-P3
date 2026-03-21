using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida
{
    public interface ICrearClientePuertoDeSalida
    {
        CrearClienteEnvoltorio ClienteCreado { get; }// propiedad que devuelve el envoltorio con la respuesta del caso de uso
        Task Manejar(CrearClienteEnvoltorio crearClienteEnvoltorio);//
    }
}
