using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;

namespace PracticaPresentadores.ClientePresentadores
{
    public class CrearClientePresentador : ICrearClientePuertoDeSalida
    {
        
        public CrearClienteEnvoltorio ClienteCreado { get; private set; }
        //para que el cotrolador acceda a la respuesta
        

        public CrearClientePresentador()
        {
            ClienteCreado = new CrearClienteEnvoltorio(); // asigna un valor inicial para evitar error
            
        }


        public Task Manejar(CrearClienteEnvoltorio crearClienteEnvoltorio) 
        {
            ClienteCreado = crearClienteEnvoltorio;
            return Task.CompletedTask; // devuelve una tarea completada
        }
    }
}
