using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;

namespace PracticaControladores.TipoProductoControladores
{
    public class ActualizarTipoProductoControlador : IActualizarTipoProductoControlador
    {
        // Inyecta el puerto de entrada para pasar la solicitud al Caso de Uso
        private readonly IActualizarTipoProductoPuertoDeEntrada _actualizartipoproductopuertodeentrada;
        // Inyecta el puerto de salida para obtener la respuesta del Presentador
        private readonly IActualizarTipoProductoPuertoDeSalida _presentador;

        public ActualizarTipoProductoControlador(IActualizarTipoProductoPuertoDeEntrada actualizarTipoProductoPuertoDeEntrada, IActualizarTipoProductoPuertoDeSalida presentador)
        {
            _actualizartipoproductopuertodeentrada = actualizarTipoProductoPuertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ActualizarTipoProductoEnvoltorio> ActualizarTipoProducto(ActualizarTipoProductoSolicitud actualizarTipoProductoSolicitud)
        {
            //llama al Caso de Uso para manejar la solicitud de actualización
            await _actualizartipoproductopuertodeentrada.Manejar(actualizarTipoProductoSolicitud);

            // devuelve la respuesta recibida del Presentador
            return _presentador.TipoProductoActualizado;
        }


    }
}

