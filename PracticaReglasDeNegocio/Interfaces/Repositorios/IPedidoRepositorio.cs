using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.Agregado;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Repositorios
{
    public interface IPedidoRepositorio : IUnidadDeTrabajo
    {
        Task CrearPedido(Pedido pedido);
        Task CrearDetallePedido(DetallePedido detallePedido);
        Task<Pedido> ObtenerPedidoPorId(int idPedido);
        Task<List<Pedido>> ObtenerTodosPedidos();
        Task ActualizarPedido(Pedido pedido);
        Task BorrarPedido(int idPedido);
        Task<Pedido> ObtenerDetallePedido (int idPedido);
    }
}
