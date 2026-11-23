using Practica.Entidades.Entidades;
using Practica.Entidades.Enums;
using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.PedidoCasoDeUso
{
    public class ActualizarEstadoPedidoCasoDeUso : IActualizarPedidoPuertoDeEntrada
    {
        private readonly IPedidoRepositorio _pedidoRepositorio;
        private readonly IVentaRepositorio _ventaRepositorio;
        private readonly IActualizarPedidoPuertoDeSalida _presentador;

        public ActualizarEstadoPedidoCasoDeUso(
            IPedidoRepositorio pedidoRepositorio,
            IVentaRepositorio ventaRepositorio,
            IActualizarPedidoPuertoDeSalida presentador)
        {
            _pedidoRepositorio = pedidoRepositorio;
            _ventaRepositorio = ventaRepositorio;
            _presentador = presentador;
        }

        public async Task Manejar(ActualizarPedidoSolicitud solicitud)
        {
            var respuesta = new ActualizarPedidoEnvoltorio();
            var errores = new List<ValidacionErrorDTO>();

            // obtener pedido existente
            var pedidoExistente = await _pedidoRepositorio.ObtenerPedidoPorId(solicitud.IdPedido);
            if (pedidoExistente == null)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdPedido",
                    ErrorMessage = "El pedido ingresado no existe"
                });
                respuesta.Errores = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            // validaciones de estado 
            switch (solicitud.Estado)
            {
                case EstadoPedido.Entregado:
                    if (pedidoExistente.Estado != EstadoPedido.Pendiente)
                        errores.Add(new ValidacionErrorDTO
                        {
                            PropertyName = "Estado",
                            ErrorMessage = "Solo se puede entregar un pedido pendiente"
                        });

                    //si se entrega, el método de pago es obligatorio
                    if (solicitud.MetodoPago == null)
                        errores.Add(new ValidacionErrorDTO
                        {
                            PropertyName = "MetodoPago",
                            ErrorMessage = "Debe seleccionar un método de pago al entregar el pedido"
                        });

                    // al entregar se registra una venta, y toda venta tiene un vendedor
                    if (solicitud.IdUsuario <= 0)
                        errores.Add(new ValidacionErrorDTO
                        {
                            PropertyName = "IdUsuario",
                            ErrorMessage = "No se pudo identificar al usuario que entrega el pedido"
                        });
                    break;

                case EstadoPedido.Cancelado:
                    if (pedidoExistente.Estado != EstadoPedido.Pendiente)
                        errores.Add(new ValidacionErrorDTO
                        {
                            PropertyName = "Estado",
                            ErrorMessage = "Solo se puede cancelar un pedido pendiente"
                        });
                    break;

                case EstadoPedido.Pendiente:
                    errores.Add(new ValidacionErrorDTO
                    {
                        PropertyName = "Estado",
                        ErrorMessage = "No se puede volver a poner un pedido pendiente"
                    });
                    break;
            }

            if (errores.Any())
            {
                respuesta.Errores = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            // actualizar estado
            pedidoExistente.Estado = solicitud.Estado;
            pedidoExistente.FechaActualizado = DateTime.Now;

            Venta? ventaGenerada = null;

            //solo guardamos el método de pago si el estado es Entregado
            if (solicitud.Estado == EstadoPedido.Entregado)
            {
                pedidoExistente.MetodoPago = solicitud.MetodoPago;

                // al entregar el pedido se registra la venta con los mismos productos, precios y cliente
                var pedidoCompleto = await _pedidoRepositorio.ObtenerDetallePedido(pedidoExistente.Id);
                ventaGenerada = ConstruirVenta(pedidoCompleto, solicitud);

                if (ventaGenerada != null)
                    await _ventaRepositorio.CrearVenta(ventaGenerada);
            }

            // un solo guardado: el cambio de estado y la venta se hacen juntos o no se hace ninguno
            await _pedidoRepositorio.GuardarCambios();

            respuesta.IdPedido = pedidoExistente.Id;
            respuesta.Mensaje = ventaGenerada != null
                ? $"Estado actualizado a {solicitud.Estado}. Se registró la venta #{ventaGenerada.Id}."
                : solicitud.Estado == EstadoPedido.Entregado
                    ? $"Estado actualizado a {solicitud.Estado}. El pedido es anterior al registro de precios y unidades, por eso no generó una venta."
                    : $"Estado actualizado a {solicitud.Estado}";
            await _presentador.Manejar(respuesta);
        }

        // Arma la venta a partir del pedido. Devuelve null si el pedido no tiene unidad y precio
        // en todas sus líneas (pedidos anteriores a ese registro): en ese caso no se puede generar la venta.
        private static Venta? ConstruirVenta(Pedido? pedido, ActualizarPedidoSolicitud solicitud)
        {
            if (pedido == null)
                return null;

            var detalles = pedido.Detalles.Where(d => !d.Borrado).ToList();

            if (detalles.Count == 0 || detalles.Any(d => !d.IdUnidadVenta.HasValue || d.Precio <= 0))
                return null;

            var ahora = DateTime.Now;

            return new Venta
            {
                Fecha = ahora,
                IdCliente = pedido.IdCliente,
                IdUsuario = solicitud.IdUsuario,
                Estado = EstadoVenta.Activa,
                MetodoPago = solicitud.MetodoPago!.Value,
                TipoEntrega = pedido.TipoEntrega,
                IdPedido = pedido.Id,
                CreadoPor = solicitud.IdUsuario,
                FechaCreado = ahora,
                FechaActualizado = ahora,
                Detalles = detalles.Select(d => new DetalleVenta
                {
                    IdUnidadVenta = d.IdUnidadVenta!.Value,
                    Cantidad = d.Cantidad,
                    Precio = Math.Round((decimal)d.Precio, 2),
                    CreadoPor = solicitud.IdUsuario,
                    FechaCreado = ahora,
                    FechaActualizado = ahora
                }).ToList()
            };
        }
    }
}