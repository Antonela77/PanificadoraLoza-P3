namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PresentacionPuertosDeSalida
{
    public interface IActualizarPresentacionPuertoDeSalida
    {
        Task Manejar(bool actualizado, string? error);
    }

}