using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.DTOs.PedidoDTOs;

namespace PracticaReglasDeNegocio.Agregado
{
    public class PedidoAgregado : Pedido //clase PedidoAgregado que hereda de Pedido
                                         //contiene la lógica para agregar detalles al pedido
    {
        readonly private List<DetallePedido> _detallePedido = new(); //inicializo una lista detalles de pedido del tipo DetallePedido
        public IReadOnlyCollection<DetallePedido> DetallesPedido => _detallePedido; //propiedad solo lectura expone la lista de detalles de pedido
       

        public void AgregarDetalle(int idPedido, int productId,  int quantity) //método para agregar un detalle al pedido que recibe idPedido, idProducto y cantidad
        {
            

            DetallePedido pedidoExistente = null; //verifica si ya existe un detalle para con ese producto

            foreach (var d in _detallePedido) //recorre la lista de detalles de pedido
            {
                if (d.IdProducto == productId) //si hay un detalle con el mismo id de producto
                {
                    pedidoExistente = d; //asigna ese detalle a la variable pedidoExistente
                }
            }

            if (pedidoExistente != null) //si se encontró un detalle existente
            {
                quantity += pedidoExistente.Cantidad; //suma la cantidad nueva a la existente
                _detallePedido.Remove(pedidoExistente);//elimina el detalle anterior de la lista
            }

            _detallePedido.Add(new DetallePedido(idPedido, productId, quantity)); //agrega un detalle con la cantidad actualizada a la lista
        }
        //Un pedido no tiene dos líneas del mismo producto
        public static PedidoAgregado From(CrearPedidoSolicitudDTO orderDto) //método estático que mapea un DTO de pedido a un PedidoAgregado
        {
            //Mapeamos el DTO en el PedidoAgregado
            PedidoAgregado order = new()
            {
                IdCliente = orderDto.IdCliente,
                FechaPedido = orderDto.FechaPedido
                

            };


            foreach (var item in orderDto.DetallesPedido) //recorre cada detalle en el DTO de pedido
            {
                order.AgregarDetalle(0,
                    item.IdProducto,
                   
                    item.Cantidad);
            }
            return order;
        }
    }
}