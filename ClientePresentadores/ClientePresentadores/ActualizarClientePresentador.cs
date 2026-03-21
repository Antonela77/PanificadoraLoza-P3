using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;

namespace PracticaPresentadores.ClientePresentadores
{

    public class ActualizarClientePresentador : IActualizarClientePuertoDeSalida
    {
        public ActualizarClienteEnvoltorio ClienteActualizado { get; private set; }
        // get para que pueda ser leido desde fuera de la clase y private set para que solo pueda ser modificado desde dentro de la clase

        public ActualizarClientePresentador() //constructor sin parámetros que inicializa la propiedad ClienteActualizado
        {
            ClienteActualizado = new ActualizarClienteEnvoltorio(); //creo una instancia vacía de ActualizarClienteEnvoltorio de tipo ClienteActualizado donde se guardará la respuesta del caso de uso
        }



        public Task Manejar(ActualizarClienteEnvoltorio clienteActualizadoEnvoltorio) //clienteActualizadoEnvoltorio es un objeto que contiene la información del cliente actualizado y es de tipo ActualizarClienteEnvoltorio
        {

            ClienteActualizado = clienteActualizadoEnvoltorio; //asigno lo que viene en clienteActualizadoEnvoltorio a la propiedad ClienteActualizado para que pueda ser accedida desde fuera de la clase
            return Task.CompletedTask; //devuelvo una tarea completada
        }
    }
}

