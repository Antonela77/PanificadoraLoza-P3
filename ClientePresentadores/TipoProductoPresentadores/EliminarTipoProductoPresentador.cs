using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;

namespace PracticaPresentadores.TipoProductoPresentadores
{
    public class EliminarTipoProductoPresentador : IEliminarTipoProductoPuertoDeSalida
    {
        public EliminarTipoProductoEnvoltorio TipoProductoEliminado { get; private set; }

        public EliminarTipoProductoPresentador()
        {
            TipoProductoEliminado = new EliminarTipoProductoEnvoltorio();
        }
        public Task Manejar(EliminarTipoProductoEnvoltorio eliminarTipoProductoEnvoltorio)

        {

            TipoProductoEliminado = eliminarTipoProductoEnvoltorio;
            return Task.CompletedTask;
        }
    }
}
