using PracticaPresentadores.ClientePresentadores;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaPresentadores.ClientePresentadores
{
    public class BorrarClientePresentador :IEliminarClientePuertoDeSalida
    {
        public BorrarClienteEnvoltorio ClienteEliminado { get; private set; }
        
        public BorrarClientePresentador()
        {
            ClienteEliminado = new BorrarClienteEnvoltorio();  
        }
        public Task Manejar (BorrarClienteEnvoltorio borrarClienteEnvoltorio)

        {
         
          ClienteEliminado = borrarClienteEnvoltorio;
          return Task.CompletedTask;
        }

    }
}

