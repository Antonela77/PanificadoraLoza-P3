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
    public class ActualizarPedidoPresentador : IActualizarPedidoPuertoDeSalida
    {
        public ActualizarPedidoEnvoltorio PedidoActualizado { get; private set; }
        // get para que pueda ser leido desde fuera de la clase y private set para que solo pueda ser modificado desde dentro de la clase

        public ActualizarPedidoPresentador() //constructor sin parámetros que inicializa la propiedad EstadoPedidoActualizado
        {
            PedidoActualizado = new ActualizarPedidoEnvoltorio(); //creo una instancia vacía de ActualizarPedidoEnvoltorio de tipo EstadoPedidoActualizado donde se guardará la respuesta del caso de uso
        }



        public Task Manejar(ActualizarPedidoEnvoltorio pedidoActualizadoEnvoltorio) //pedidoActualizadoEnvoltorio es un objeto que contiene la información del pedido actualizado y es de tipo ActualizarPedidoEnvoltorio
        {

            PedidoActualizado = pedidoActualizadoEnvoltorio; //asigno lo que viene en pedidoActualizadoEnvoltorio a la propiedad EstadoPedidoActualizado para que pueda ser accedida desde fuera de la clase
            return Task.CompletedTask; //devuelvo una tarea completada
        }
    }
}
