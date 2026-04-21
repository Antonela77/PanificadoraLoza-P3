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

        // cantidad mínima de horas de anticipación requeridas para hacer un pedido
        // se define como constante para que sea fácil de modificar en el futuro
        private const int HorasMinimas = 48;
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
                errores.Add(new ValidacionErrorDTO { PropertyName = "IdCliente", ErrorMessage = "El cliente no existe." });

            // Validar tipo de producto
            foreach (var detalle in pedidoDTO.DetallesPedido) // recorro cada detalle del pedido
            {
                var tipo = await _tipoProductoRepositorio.ObtenerTipoProductoPorId(detalle.IdProducto); // obtengo el tipo de producto por id
                if (tipo == null)
                    errores.Add(new ValidacionErrorDTO { PropertyName = "IdProducto", ErrorMessage = $"El tipo de producto con ID {detalle.IdProducto} no existe." });
            }

            // ---- anticipación mínima de 48 horas ----
            // Calculamos la diferencia entre la fecha de entrega pedida y el momento actual.
            // Si la diferencia es menor a 48hs, el pedido no puede registrarse 

            var horasDeAnticipacion = (pedidoDTO.FechaEntrega - DateTime.Now).TotalHours;
            if (horasDeAnticipacion < HorasMinimas)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "FechaEntrega",
                    ErrorMessage = $"La fecha de entrega debe ser al menos {HorasMinimas} horas después de la fecha actual. " +
                                   $"La fecha mínima permitida es {DateTime.Now.AddHours(HorasMinimas):dd/MM/yyyy HH:mm} hs."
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

                Validador.Contra(pedidoDTO.FechaPedido, "FechaPedido")
                        .NoFutura();

                foreach (var detalle in pedidoDTO.DetallesPedido)
                {
                    Validador.Contra(detalle.Cantidad, "Cantidad")
                        .Min(1)
                        .Max(100);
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

            PedidoAgregado pedidoAgregado = new PedidoAgregado();// creo una instancia de PedidoAgregado donde voy a guardar el pedido y sus detalles
            pedidoAgregado = PedidoAgregado.From(pedidoDTO); // mapeo de pedidoDTO a pedidoAgregado
            await _pedidoRepositorio.CrearPedido(pedidoAgregado);//llamo al repositorio para crear el pedido y le paso el pedidoAgregado
            await _pedidoRepositorio.GuardarCambios();

            foreach (var detalle in pedidoAgregado.DetallesPedido) // recorro cada detalle del pedido agregado
            {
                var detallePedido = new DetallePedido // creo una nueva instancia de DetallePedido
                (
                   pedidoAgregado.Id,// mapeo del id del pedido creado a entidad detallepedido
                   detalle.IdProducto,
                   detalle.Cantidad
                // mapeo de la fecha validada               
                )
                {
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
