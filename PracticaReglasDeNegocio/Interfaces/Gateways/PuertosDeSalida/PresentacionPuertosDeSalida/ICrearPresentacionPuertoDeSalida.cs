namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PresentacionPuertosDeSalida
{
    public interface ICrearPresentacionPuertoDeSalida
    {
        Task Manejar(bool guardado, string? error);
    }


}