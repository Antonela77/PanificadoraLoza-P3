using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.PedidoCasoDeUso
{
    public class ObtenerTodosPedidoCasoDeUso : IObtenerTodosPedidoPuertoDeEntrada
    {
        // declaro el repositorio que se va a usar para acceder a los clientes
        readonly IPedidoRepositorio _pedidoRepositorio;
        readonly IObtenerTodosPedidoPuertoDeSalida _pedidoPresentador;

        public ObtenerTodosPedidoCasoDeUso(IPedidoRepositorio pedidoRepositorio, IObtenerTodosPedidoPuertoDeSalida pedidoPresentador)
        {
            _pedidoRepositorio = pedidoRepositorio;
            _pedidoPresentador = pedidoPresentador;
        }

        public async Task Manejar()
        {

            var respuesta = new ObtenerTodosPedidoEnvoltorio();

            var pedidoDTO = new List<ListadoPedidoDTO>();

            // traigo todos los pedidos desde el repositorio
            var pedidos = await _pedidoRepositorio.ObtenerTodosPedidos();

            // verifico si no hay pedidos y devuelve una lista vacía
            if (pedidos == null || pedidos.Count == 0)
            {

                respuesta.Pedidos = pedidoDTO;
                await _pedidoPresentador.Manejar(respuesta);
                return;
            }

            // copia cada pedido de la entidad a un DTO PedidoRespuestaDTO
            //foraeach para recorrer la lista  de pedidos
            foreach (var pedido in pedidos)
            {
                var pedidoRespuesta = new ListadoPedidoDTO(
                    idPedido: pedido.Id,
                    idCliente: pedido.Cliente.Id,
                    nombreCliente: pedido.Cliente.NombreCliente,
                    apellidoCliente: pedido.Cliente.ApellidoCliente,
                    direccion: pedido.Cliente.Direccion,
                    telefono: pedido.Cliente.Telefono,
                    fechaPedido: pedido.FechaPedido,
                    estado: pedido.Estado,
                    tipoEntrega: pedido.TipoEntrega,
                    fechaEntrega: pedido.FechaEntrega

                );
                pedidoDTO.Add(pedidoRespuesta);
            }

            // asigno la lista final de pedidos transformados al envoltorio de respuesta
            respuesta.Pedidos = pedidoDTO;

            await _pedidoPresentador.Manejar(respuesta);
        }
    }
}
