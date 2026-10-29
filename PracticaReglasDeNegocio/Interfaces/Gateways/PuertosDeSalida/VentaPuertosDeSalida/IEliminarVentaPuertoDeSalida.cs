using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida
{
    public interface IEliminarVentaPuertoDeSalida
    {
        EliminarVentaEnvoltorio VentaEliminada { get; }
        Task Manejar(EliminarVentaEnvoltorio envoltorio);
    }
}
