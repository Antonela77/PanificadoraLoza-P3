using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida
{
    public interface IActualizarUnidadVentaPuertoDeSalida
    {
        UnidadVentaActualizarEnvoltorio UnidadActualizada { get; }
        Task Manejar(UnidadVentaActualizarEnvoltorio envoltorio);
    }
}