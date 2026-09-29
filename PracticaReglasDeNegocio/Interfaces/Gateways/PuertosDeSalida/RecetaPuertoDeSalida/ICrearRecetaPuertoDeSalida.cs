using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida
{
    public interface ICrearRecetaPuertoDeSalida
    {
        CrearRecetaEnvoltorio RecetaCreada { get; }
        Task Manejar(CrearRecetaEnvoltorio envoltorio);
    }
}