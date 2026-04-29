namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PresentacionPuertosDeEntrada
{

    public interface IEliminarPresentacionPuertoDeEntrada
    {
        Task Manejar(int idPresentacion);
    }
}