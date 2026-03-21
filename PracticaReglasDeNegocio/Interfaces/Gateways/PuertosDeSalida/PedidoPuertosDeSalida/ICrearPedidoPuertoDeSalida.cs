using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida
{
    public interface ICrearPedidoPuertoDeSalida
    {
        CrearPedidoEnvoltorio PedidoCreado { get; }// propiedad que devuelve el envoltorio con la respuesta del caso de uso
        Task Manejar(CrearPedidoEnvoltorio crearPedidoEnvoltorio);//
    }
}
