using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;

namespace PracticaPresentadores.TipoProductoPresentadores
{
    public class ObtenerTipoProductoPorIdPresentador : IObtenerTipoProductoPorIdPuertoDeSalida
    {
        public ObtenerTipoProductoPorIdEnvoltorio TipoProductoObtenido { get; private set; }

        public ObtenerTipoProductoPorIdPresentador()
        {
            TipoProductoObtenido = new ObtenerTipoProductoPorIdEnvoltorio();
        }


        public Task Manejar(ObtenerTipoProductoPorIdEnvoltorio tipoProductoObtenidoEnvoltorio)
        {
            TipoProductoObtenido = tipoProductoObtenidoEnvoltorio;
            return Task.CompletedTask;
        }
    }
}
