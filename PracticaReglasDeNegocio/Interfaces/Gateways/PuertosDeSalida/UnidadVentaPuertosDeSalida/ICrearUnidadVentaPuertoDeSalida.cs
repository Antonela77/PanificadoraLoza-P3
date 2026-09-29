using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida
{
    public interface ICrearUnidadVentaPuertoDeSalida
    {
        UnidadVentaCrearEnvoltorio UnidadCreada { get; }
        Task Manejar(UnidadVentaCrearEnvoltorio envoltorio);
    }
}