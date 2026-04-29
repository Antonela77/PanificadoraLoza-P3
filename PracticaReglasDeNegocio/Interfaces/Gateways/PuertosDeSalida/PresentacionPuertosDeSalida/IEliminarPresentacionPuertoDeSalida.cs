namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PresentacionPuertosDeSalida
{

    public interface IEliminarPresentacionPuertoDeSalida
    {
        Task Manejar(bool eliminado, string? error);
    }
}