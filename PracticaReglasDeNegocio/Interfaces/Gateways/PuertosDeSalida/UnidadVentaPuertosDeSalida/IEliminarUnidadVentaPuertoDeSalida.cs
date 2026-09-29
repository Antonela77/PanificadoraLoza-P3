using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida
{
    public interface IEliminarUnidadVentaPuertoDeSalida
    {
        UnidadVentaEliminarEnvoltorio UnidadEliminada { get; }
        Task Manejar(UnidadVentaEliminarEnvoltorio envoltorio);
    }
}