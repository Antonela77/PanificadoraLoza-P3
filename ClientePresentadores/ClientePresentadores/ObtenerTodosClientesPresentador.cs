using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PracticaPresentadores.ClientePresentadores
{
    public class ObtenerTodosClientesPresentador : IObtenerTodosClientesPuertoDeSalida
    {
        public ObtenerTodosClientesEnvoltorio ClientesObtenidos {  get; private set; }

        
        public ObtenerTodosClientesPresentador()
        {
            ClientesObtenidos = new ObtenerTodosClientesEnvoltorio(); 
        }

        public Task Manejar (ObtenerTodosClientesEnvoltorio clientesObtenidosEnvoltorio)
        {
            ClientesObtenidos = clientesObtenidosEnvoltorio;
                return Task.CompletedTask;
        }
    }
}
