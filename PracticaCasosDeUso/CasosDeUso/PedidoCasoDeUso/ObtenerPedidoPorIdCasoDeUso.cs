using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.PedidoCasoDeUso
{
    public class ObtenerPedidoPorIdCasoDeUso : IObtenerPedidoPorIdPuertoDeEntrada
    {
        readonly IObtenerPedidoPorIdPuertoDeSalida _presentador;
        readonly IPedidoRepositorio _obtenerdetallepedidoRepositorio;

        public ObtenerPedidoPorIdCasoDeUso(IPedidoRepositorio obtenerporidrepositorio, IObtenerPedidoPorIdPuertoDeSalida presentador)
        {
            _presentador = presentador;
            _obtenerdetallepedidoRepositorio = obtenerporidrepositorio;
        }
        public async Task Manejar(int idPedido)
        {

            var pedidoRespuesta = new ObtenerPedidoPorIdEnvoltorio(); //crea un objeto que va a contener la respuesta

            var pedido = await _obtenerdetallepedidoRepositorio.ObtenerDetallePedido(idPedido); //llama al repositorio


            if (pedido == null)
            {
                pedidoRespuesta.ErroresValidacion.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Guardado",
                    ErrorMessage = "El pedido ingresado no existe o fue eliminado"

                });

                await _presentador.Manejar(pedidoRespuesta);
                return;
            }
            pedidoRespuesta.Pedido = new ListadoPedidoDTO(
                    pedido.Id,              
                    pedido.Cliente.Id,            
                    pedido.Cliente.NombreCliente, 
                    pedido.Cliente.ApellidoCliente,
                    pedido.Cliente.Telefono,
                    pedido.Cliente.Direccion,
                    pedido.FechaPedido,
                    pedido.Estado
                    );

            await _presentador.Manejar(pedidoRespuesta); //llama al presentador para que maneje la respuesta, en este caso muestra los datos del tipo de producto obtenido
        }
    }
}
