using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using Practica.Entidades.Enums;

namespace PracticaCasosDeUso.CasosDeUso.PedidoCasoDeUso
{
    public class ActualizarEstadoPedidoCasoDeUso : IActualizarPedidoPuertoDeEntrada
    {
        private readonly IPedidoRepositorio _pedidoRepositorio;
        private readonly IActualizarPedidoPuertoDeSalida _presentador;

        public ActualizarEstadoPedidoCasoDeUso(
            IPedidoRepositorio pedidoRepositorio,
            IActualizarPedidoPuertoDeSalida presentador)
        {
            _pedidoRepositorio = pedidoRepositorio;
            _presentador = presentador;
        }

        public async Task Manejar(ActualizarPedidoSolicitud solicitud)
        {
            var respuesta = new ActualizarPedidoEnvoltorio();
            var errores = new List<ValidacionErrorDTO>();

            // Obtener pedido existente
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

            // Validaciones de estado
            switch (solicitud.Estado) //switch para validar el estado del pedido
            {
                case EstadoPedido.Entregado:
                    if (pedidoExistente.Estado != EstadoPedido.Pendiente)
                        errores.Add(new ValidacionErrorDTO
                        {
                            PropertyName = "Estado",
                            ErrorMessage = "Solo se puede entregar un pedido pendiente"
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

            // Actualizar estado
            pedidoExistente.Estado = solicitud.Estado;
            pedidoExistente.FechaActualizado = DateTime.Now;

            // Guardar cambios en la base
            await _pedidoRepositorio.GuardarCambios();

            respuesta.IdPedido = pedidoExistente.Id;
            respuesta.Mensaje = $"Estado actualizado a {solicitud.Estado}";
            await _presentador.Manejar(respuesta);
        }
    }
}
