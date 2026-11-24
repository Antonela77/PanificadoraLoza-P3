using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;

namespace PracticaControladores.TipoProductoControladores
{
    public class GuardarProductoControlador : IGuardarProductoControlador
    {
        private readonly IGuardarProductoPuertoDeEntrada _puertoDeEntrada;
        private readonly IGuardarProductoPuertoDeSalida _presentador;

        public GuardarProductoControlador(IGuardarProductoPuertoDeEntrada puertoDeEntrada, IGuardarProductoPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<GuardarProductoEnvoltorio> GuardarProducto(GuardarProductoSolicitudDTO solicitud)
        {
            await _puertoDeEntrada.Manejar(solicitud);
            return _presentador.ProductoGuardado;
        }
    }
}
