using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;

namespace PracticaControladores.PedidoControladores
{
    public class CrearPedidoControlador : ICrearPedidoControlador
    {
        readonly ICrearPedidoPuertoDeEntrada _crearPedidoPuertoDeEntrada;
        readonly ICrearPedidoPuertoDeSalida _presentador;

        public CrearPedidoControlador(ICrearPedidoPuertoDeEntrada crearPedidoPuertoDeEntrada, ICrearPedidoPuertoDeSalida presentador)
        {
            _crearPedidoPuertoDeEntrada = crearPedidoPuertoDeEntrada;
            _presentador = presentador;//asigna los objetos a campos privados
        }

        public async Task<CrearPedidoEnvoltorio> CrearPedido(CrearPedidoSolicitudDTO crearPedidoSolicitud) // recibe CrearPedidoSolicitud
        {
            await _crearPedidoPuertoDeEntrada.Manejar(crearPedidoSolicitud);//llama al puerto de entrada del caso de uso CrearPedidoCasoDeUso y le pasa el objeto CrearPedidoSolicitudDTO para que maneje la creación del pedido
            return _presentador.PedidoCreado; //retorna el envoltorio del pedido creado
        }
    }
}
