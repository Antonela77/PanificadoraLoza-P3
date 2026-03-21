using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;

namespace PracticaControladores.TipoProductoControladores
{
    public class ObtenerTipoProductoPorIdControlador : IObtenerTipoProductoPorIdControlador
    {
        private readonly IObtenerTipoProductoPorIdPuertoDeEntrada _obtenerTipoPoridPuertoDeEntrada;
        private readonly IObtenerTipoProductoPorIdPuertoDeSalida _presentador;

        public ObtenerTipoProductoPorIdControlador(IObtenerTipoProductoPorIdPuertoDeEntrada obtenerTipoPoridPuertoDeEntrada, IObtenerTipoProductoPorIdPuertoDeSalida presentador)
        {
            _obtenerTipoPoridPuertoDeEntrada = obtenerTipoPoridPuertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ObtenerTipoProductoPorIdEnvoltorio> ObtenerTipoProductoPorId(int IdTipoProducto)
        {
            await _obtenerTipoPoridPuertoDeEntrada.Manejar(IdTipoProducto);
            return _presentador.TipoProductoObtenido;
        }
    }
}
