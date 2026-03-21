using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;

namespace PracticaPresentadores.TipoProductoPresentadores
{
    public class ActualizarTipoProductoPresentador : IActualizarTipoProductoPuertoDeSalida
    {
        public ActualizarTipoProductoEnvoltorio TipoProductoActualizado { get; private set; }
        // get para que pueda ser leido desde fuera de la clase y private set para que solo pueda ser modificado desde dentro de la clase

        public ActualizarTipoProductoPresentador() //constructor sin parámetros que inicializa la propiedad TipoProductoActualizado
        {
            TipoProductoActualizado = new ActualizarTipoProductoEnvoltorio(); //creo una instancia vacía de ActualizarTipoProductoEnvoltorio de tipo TipoProductoActualizado         donde se guardará la respuesta del caso de uso
        }



        public Task Manejar(ActualizarTipoProductoEnvoltorio tipoProductoActualizadoEnvoltorio) //tipoProductoActualizadoEnvoltorio es un objeto que contiene la información del tipo de producto actualizado y es de tipo ActualizarTipoProductoEnvoltorio 
        {

            TipoProductoActualizado = tipoProductoActualizadoEnvoltorio; //asigno lo que viene en tipoProductoActualizadoEnvoltorio a la propiedad TipoProductoActualizado para que pueda ser accedida desde fuera de la clase
            return Task.CompletedTask; //devuelvo una tarea completada
        }
    }
}
