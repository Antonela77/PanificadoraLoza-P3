using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaPresentadores.PedidoPresentadores
{
    public class CrearPedidoPresentador : ICrearPedidoPuertoDeSalida
    {
        public CrearPedidoEnvoltorio PedidoCreado { get; private set; }
        //para que el cotrolador acceda a la respuesta


        public CrearPedidoPresentador()
        {
            PedidoCreado = new CrearPedidoEnvoltorio(); // asigna un valor inicial para evitar error

        }


        public Task Manejar(CrearPedidoEnvoltorio crearPedidoEnvoltorio)
        {
            PedidoCreado = crearPedidoEnvoltorio;
            return Task.CompletedTask; // devuelve una tarea completada
        }
    }
}
