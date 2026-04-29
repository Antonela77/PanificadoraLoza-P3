namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PresentacionPuertosDeEntrada
{

    public interface IActualizarPresentacionPuertoDeEntrada
    {
        Task Manejar(ActualizarPresentacionDTO solicitud);
    }
}