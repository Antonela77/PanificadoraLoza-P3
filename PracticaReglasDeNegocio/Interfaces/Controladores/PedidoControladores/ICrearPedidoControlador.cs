using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores
{
    public interface ICrearPedidoControlador
    {
        Task<CrearPedidoEnvoltorio> CrearPedido(CrearPedidoSolicitudDTO crearPedidoSolicitud);
        //define un método asíncrono (task) que recibe un dto con los datos y devuelve un envoltorio con la respuesta
    }
}
