using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;

namespace PracticaPresentadores.TipoProductoPresentadores
{
    public class CrearTipoProductoPresentador : ICrearTipoProductoPuertoDeSalida
    {
        public CrearTipoProductoEnvoltorio TipoProductoCreado { get; private set; }
        //para que el cotrolador acceda a la respuesta


        public CrearTipoProductoPresentador()
        {
            TipoProductoCreado = new CrearTipoProductoEnvoltorio(); // asigna un valor inicial para evitar error

        }


        public Task Manejar(CrearTipoProductoEnvoltorio crearTipoProductoEnvoltorio)
        {
            TipoProductoCreado = crearTipoProductoEnvoltorio;
            return Task.CompletedTask; // devuelve una tarea completada
        }
    }
}
