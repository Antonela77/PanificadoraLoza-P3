using Practica.Entidades.Enums;
using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.PedidoCasoDeUso
{
    public class ObtenerDetallePedidoCasoDeUso : IObtenerDetallePedidoPuertoDeEntrada
    {
        readonly IPedidoRepositorio _pedidoRepositorio;
        readonly IObtenerDetallePedidoPuertoDeSalida _pedidoPresentador; // El presentador recibirá el Envoltorio

        public ObtenerDetallePedidoCasoDeUso(IPedidoRepositorio pedidoRepositorio, IObtenerDetallePedidoPuertoDeSalida pedidoPresentador)
        {
            _pedidoRepositorio = pedidoRepositorio;
            _pedidoPresentador = pedidoPresentador;
        }

        public async Task Manejar(int idPedido)
        {
            // 1. Inicializar el envoltorio de respuesta
            var detalleRespuesta = new ObtenerDetalleEnvoltorio();

            // 2. Obtener datos completos del Repositorio (Carga Eager: Cliente, Detalles, Producto, UnidadVenta)
            var pedido = await _pedidoRepositorio.ObtenerDetallePedido(idPedido);

            if (pedido == null)
            {
                detalleRespuesta.ErroresValidacion.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Guardado",
                    ErrorMessage = "El pedido ingresado no existe o fue eliminado"

                });

                await _pedidoPresentador.Manejar(detalleRespuesta);
                return;
            }


            // Mapear detalles del pedido
            var detallesDTO = pedido.Detalles?.Select(d => new DetallePedidoDTO
            {
                IdProducto = d.IdProducto,
                Cantidad = d.Cantidad,
                Tipo = d.Producto?.Tipo ?? "Producto no encontrado",
                // Los pedidos anteriores al registro de unidades y precios tienen estos datos vacíos
                IdUnidadVenta = d.IdUnidadVenta ?? 0,
                NombreUnidad = d.UnidadVenta == null ? null : NombreDeUnidad(d.UnidadVenta.Unidad.ToString()),
                Precio = Math.Round((decimal)d.Precio, 2)
            }).ToList() ?? new List<DetallePedidoDTO>();


            // Mapear datos del pedido
            var respuestaDTO = new ListadoPedidoDTO(
                idPedido: pedido.Id,
                idCliente: pedido.Cliente.Id,
                nombreCliente: pedido.Cliente.NombreCliente,
                apellidoCliente: pedido.Cliente.ApellidoCliente,
                direccion: pedido.Cliente.Direccion,
                telefono: pedido.Cliente.Telefono,
                estado: pedido.Estado,
                fechaPedido: pedido.FechaPedido,
                tipoEntrega: pedido.TipoEntrega,
                fechaEntrega: pedido.FechaEntrega,
                fechaCambioEstado: pedido.Estado == EstadoPedido.Pendiente ? null : pedido.FechaActualizado
            );

            // 5. Asignar el DTO al envoltorio y enviarlo al Presentador
            detalleRespuesta.Pedido = respuestaDTO;
            detalleRespuesta.Detalles = detallesDTO;
            detalleRespuesta.Mensaje = "Detalle de pedido obtenido con éxito.";

            await _pedidoPresentador.Manejar(detalleRespuesta);
        }

        private static string NombreDeUnidad(string valor) => valor switch
        {
            "MediaDocena" => "Media docena",
            "Kilo" => "kg",
            _ => valor
        };
    }
}
