using Practica.Entidades.Entidades;
using Practica.Validaciones;
using PracticaReglasDeNegocio.Agregado;
using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.PedidoCasoDeUso
{
    public class CrearPedidoCasoDeUso : ICrearPedidoPuertoDeEntrada
    {
        private readonly IPedidoRepositorio _pedidoRepositorio;
        private readonly ICrearPedidoPuertoDeSalida _pedidoPresentador;
        private readonly IClienteRepositorio _clienteRepositorio;
        private readonly ITipoProductoRepositorio _tipoProductoRepositorio;

        public CrearPedidoCasoDeUso(IPedidoRepositorio pedidoRepositorio,
                                     ICrearPedidoPuertoDeSalida pedidoPresentador,
                                     IClienteRepositorio clienteRepositorio,
                                     ITipoProductoRepositorio tipoProductoRepositorio)
        {
            _pedidoRepositorio = pedidoRepositorio;
            _pedidoPresentador = pedidoPresentador;
            _clienteRepositorio = clienteRepositorio;
            _tipoProductoRepositorio = tipoProductoRepositorio;
        }

        public async Task Manejar(CrearPedidoSolicitudDTO pedidoDTO)
        {
            var errores = new List<ValidacionErrorDTO>();
            var pedidoRespuesta = new CrearPedidoEnvoltorio();

            // Validar cliente
            var cliente = await _clienteRepositorio.ObtenerClientePorId(pedidoDTO.IdCliente);
            if (cliente == null)
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdCliente",
                    ErrorMessage = "El cliente no existe."
                });

            // Validar tipo de producto
            foreach (var detalle in pedidoDTO.DetallesPedido)
            {
                var tipo = await _tipoProductoRepositorio.ObtenerTipoProductoPorId(detalle.IdProducto);
                if (tipo == null)
                    errores.Add(new ValidacionErrorDTO
                    {
                        PropertyName = "IdProducto",
                        ErrorMessage = $"El tipo de producto con ID {detalle.IdProducto} no existe."
                    });
            }

            if (errores.Any())
            {
                pedidoRespuesta.ErroresValidacion = errores;
                await _pedidoPresentador.Manejar(pedidoRespuesta);
                return;
            }

            // Validaciones básicas
            try
            {
                // la fecha de pedido no puede ser futura
                Validador.Contra(pedidoDTO.FechaPedido, "FechaPedido")
                        .NoFutura();

                // la fecha de entrega debe ser al menos 2 días después de ahora
                var minimoEntrega = DateTime.Today.AddDays(2);
                if (pedidoDTO.FechaEntrega.Date < minimoEntrega)
                    throw new Exception("La fecha de entrega debe ser al menos 48 horas después de la fecha del pedido.");

                foreach (var detalle in pedidoDTO.DetallesPedido)
                {
                    Validador.Contra(detalle.Cantidad, "Cantidad")
                        .Min(1)
                        .Max(10000);

                    // el precio debe ser positivo
                    if (detalle.Precio <= 0)
                        throw new Exception("El precio de los productos debe ser mayor a cero.");
                }
            }
            catch (Exception ex)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Pedido",
                    ErrorMessage = ex.Message
                });
                pedidoRespuesta.ErroresValidacion = errores;
                await _pedidoPresentador.Manejar(pedidoRespuesta);
                return;
            }

            // crear el pedido
            PedidoAgregado pedidoAgregado = PedidoAgregado.From(pedidoDTO);
            await _pedidoRepositorio.CrearPedido(pedidoAgregado);
            await _pedidoRepositorio.GuardarCambios();

            // crear los detalles con precio
            foreach (var detalle in pedidoAgregado.DetallesPedido)
            {
                var detallePedido = new DetallePedido
                (
                    pedidoAgregado.Id,
                    detalle.IdProducto,
                    detalle.Cantidad
                )
                {
                    Precio = (float)detalle.Precio, // guarda el precio al momento del pedido
                    FechaCreado = DateTime.Now,
                    FechaActualizado = DateTime.Now
                };
                await _pedidoRepositorio.CrearDetallePedido(detallePedido);
            }
            await _pedidoRepositorio.GuardarCambios();

            pedidoRespuesta.Guardado = true;
            await _pedidoPresentador.Manejar(pedidoRespuesta);
        }
    }
}