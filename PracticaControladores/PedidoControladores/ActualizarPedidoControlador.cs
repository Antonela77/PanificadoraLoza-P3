using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;

namespace PracticaControladores.PedidoControladores
{
    public class ActualizarPedidoControlador : IActualizarPedidoControlador
    {
        // Inyecta el puerto de entrada para pasar la solicitud al Caso de Uso
        private readonly IActualizarPedidoPuertoDeEntrada _actualizarPedidoPuertoDeEntrada;
        // Inyecta el puerto de salida para obtener la respuesta del Presentador
        private readonly IActualizarPedidoPuertoDeSalida _presentador;

        public ActualizarPedidoControlador(IActualizarPedidoPuertoDeEntrada actualizarPedidoPuertoDeEntrada, IActualizarPedidoPuertoDeSalida presentador)
        {
            _actualizarPedidoPuertoDeEntrada = actualizarPedidoPuertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<ActualizarPedidoEnvoltorio> ActualizarPedido(ActualizarPedidoSolicitud actualizarPedidoSolicitud)
        {
            //llama al Caso de Uso para manejar la solicitud de actualización
            await _actualizarPedidoPuertoDeEntrada.Manejar(actualizarPedidoSolicitud);

            // devuelve la respuesta recibida del Presentador
            return _presentador.PedidoActualizado;
        }

    }
}
