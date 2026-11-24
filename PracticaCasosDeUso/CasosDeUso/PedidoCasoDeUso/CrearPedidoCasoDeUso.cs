using Practica.Entidades.Entidades;
using Practica.Entidades.Enums;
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
        private readonly IUnidadVentaRepositorio _unidadVentaRepositorio;

        // cantidad mínima de horas de anticipación requeridas para hacer un pedido
        // se define como constante para que sea fácil de modificar en el futuro
        private const int HorasMinimas = 48;
        public CrearPedidoCasoDeUso(IPedidoRepositorio pedidoRepositorio,
                                     ICrearPedidoPuertoDeSalida pedidoPresentador,
                                     IClienteRepositorio clienteRepositorio,
                                     ITipoProductoRepositorio tipoProductoRepositorio,
                                     IUnidadVentaRepositorio unidadVentaRepositorio)
        {
            _pedidoRepositorio = pedidoRepositorio;
            _pedidoPresentador = pedidoPresentador;
            _clienteRepositorio = clienteRepositorio;
            _tipoProductoRepositorio = tipoProductoRepositorio;
            _unidadVentaRepositorio = unidadVentaRepositorio;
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

            // Validar tipo de entrega
            if (!Enum.IsDefined(typeof(TipoEntrega), pedidoDTO.TipoEntrega))
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "TipoEntrega",
                    ErrorMessage = "El tipo de entrega no es válido."
                });

            // Un envío a domicilio necesita que el cliente tenga domicilio cargado
            if (cliente != null && pedidoDTO.TipoEntrega == TipoEntrega.EnvioADomicilio)
            {
                var domicilio = cliente.Direccion?.Trim();
                if (string.IsNullOrWhiteSpace(domicilio) || domicilio == "-")
                    errores.Add(new ValidacionErrorDTO
                    {
                        PropertyName = "TipoEntrega",
                        ErrorMessage = "El cliente no tiene domicilio cargado: no se puede hacer un envío a domicilio."
                    });
            }

            // Validar productos y unidades de venta.
            // El precio se toma de la lista de precios, no de lo que manda la pantalla.
            var precios = new Dictionary<(int IdProducto, int IdUnidadVenta), decimal>();
            foreach (var detalle in pedidoDTO.DetallesPedido)
            {
                var tipo = await _tipoProductoRepositorio.ObtenerTipoProductoPorId(detalle.IdProducto);
                if (tipo == null)
                {
                    errores.Add(new ValidacionErrorDTO
                    {
                        PropertyName = "IdProducto",
                        ErrorMessage = $"El tipo de producto con ID {detalle.IdProducto} no existe."
                    });
                    continue;
                }

                var unidades = await _unidadVentaRepositorio.ObtenerPorTipoProducto(detalle.IdProducto);
                var unidad = unidades.FirstOrDefault(u => u.Id == detalle.IdUnidadVenta && !u.Borrado);

                if (unidad == null)
                    errores.Add(new ValidacionErrorDTO
                    {
                        PropertyName = "IdUnidadVenta",
                        ErrorMessage = $"La unidad de venta elegida no es válida para el producto con ID {detalle.IdProducto}."
                    });
                else if (unidad.Precio <= 0)
                    errores.Add(new ValidacionErrorDTO
                    {
                        PropertyName = "Precio",
                        ErrorMessage = "El precio de los productos debe ser mayor a cero."
                    });
                else
                    precios[(detalle.IdProducto, detalle.IdUnidadVenta)] = unidad.Precio;
            }

            // ---- anticipación mínima de 48 horas ----
            // Calculamos la diferencia entre la fecha de entrega pedida y el momento actual.
            // Si la diferencia es menor a 48hs, el pedido no puede registrarse 

            var fechaMinimaEntrega = DateTime.Today.AddDays(2);
            if (pedidoDTO.FechaEntrega.Date < fechaMinimaEntrega)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "FechaEntrega",
                    ErrorMessage = $"La fecha de entrega debe ser al menos 2 días después de hoy. " +
                                   $"La fecha mínima es {fechaMinimaEntrega:dd/MM/yyyy}."
                });
            }

            // si hay errores de validación...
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

                foreach (var detalle in pedidoDTO.DetallesPedido)
                {
                    Validador.Contra(detalle.Cantidad, "Cantidad")
                        .Min(1)
                        .Max(10000);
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

            // crear los detalles con su unidad de venta y el precio de la lista al momento del pedido
            foreach (var detalle in pedidoAgregado.DetallesPedido)
            {
                var detallePedido = new DetallePedido
                (
                    pedidoAgregado.Id,
                    detalle.IdProducto,
                    detalle.Cantidad
                )
                {
                    IdUnidadVenta = detalle.IdUnidadVenta,
                    Precio = (float)precios[(detalle.IdProducto, detalle.IdUnidadVenta ?? 0)],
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