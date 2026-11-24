using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.DTOs.PedidoDTOs;

namespace PracticaReglasDeNegocio.Agregado
{
    public class PedidoAgregado : Pedido //clase PedidoAgregado que hereda de Pedido
                                         //contiene la lógica para agregar detalles al pedido
    {
        readonly private List<DetallePedido> _detallePedido = new(); //inicializo una lista detalles de pedido del tipo DetallePedido
        public IReadOnlyCollection<DetallePedido> DetallesPedido => _detallePedido; //propiedad solo lectura expone la lista de detalles de pedido


        // Un pedido no tiene dos líneas del mismo producto en la misma unidad de venta:
        // si se repite, se suman las cantidades. El mismo producto en otra unidad es otra línea.
        public void AgregarDetalle(int idPedido, int productId, int quantity, int idUnidadVenta = 0)
        {
            DetallePedido pedidoExistente = null; //verifica si ya existe un detalle con ese producto y esa unidad

            foreach (var d in _detallePedido) //recorre la lista de detalles de pedido
            {
                if (d.IdProducto == productId && (d.IdUnidadVenta ?? 0) == idUnidadVenta)
                {
                    pedidoExistente = d;
                }
            }

            if (pedidoExistente != null) //si se encontró un detalle existente
            {
                quantity += pedidoExistente.Cantidad; //suma la cantidad nueva a la existente
                _detallePedido.Remove(pedidoExistente);//elimina el detalle anterior de la lista
            }

            _detallePedido.Add(new DetallePedido(idPedido, productId, quantity)
            {
                IdUnidadVenta = idUnidadVenta > 0 ? idUnidadVenta : null
            }); //agrega un detalle con la cantidad actualizada a la lista
        }

        public static PedidoAgregado From(CrearPedidoSolicitudDTO orderDto) //método estático que mapea un DTO de pedido a un PedidoAgregado
        {
            //Mapeamos el DTO en el PedidoAgregado
            PedidoAgregado order = new()
            {
                IdCliente = orderDto.IdCliente,
                FechaPedido = orderDto.FechaPedido,
                FechaEntrega = orderDto.FechaEntrega,
                TipoEntrega = orderDto.TipoEntrega,
            };

            foreach (var item in orderDto.DetallesPedido) //recorre cada detalle en el DTO de pedido
            {
                order.AgregarDetalle(0,
                    item.IdProducto,
                    item.Cantidad,
                    item.IdUnidadVenta);
            }
            return order;
        }
    }
}