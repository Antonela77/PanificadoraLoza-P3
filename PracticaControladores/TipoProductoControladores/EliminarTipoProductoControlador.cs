using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;

namespace PracticaControladores.TipoProductoControladores
{
    public class EliminarTipoProductoControlador : IEliminarTipoProductoControlador
    {
        readonly IEliminarTipoProductoPuertoDeEntrada _eliminarTipoProductoPuertoDeEntrada;
        readonly IEliminarTipoProductoPuertoDeSalida _presentador;

        public EliminarTipoProductoControlador(IEliminarTipoProductoPuertoDeEntrada eliminarTipoProductoPuertoDeEntrada, IEliminarTipoProductoPuertoDeSalida presentador)
        {
            _eliminarTipoProductoPuertoDeEntrada = eliminarTipoProductoPuertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<EliminarTipoProductoEnvoltorio> EliminarTipoProducto(int IdTipoProducto)
        {
            await _eliminarTipoProductoPuertoDeEntrada.Manejar(IdTipoProducto);
            return _presentador.TipoProductoEliminado;
        }
    }
}
