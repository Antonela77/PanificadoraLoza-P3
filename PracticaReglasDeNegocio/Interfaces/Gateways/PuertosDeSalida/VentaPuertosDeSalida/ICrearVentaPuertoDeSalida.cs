using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida
{
    public interface ICrearVentaPuertoDeSalida
    {
        CrearVentaEnvoltorio VentaCreada { get; }
        Task Manejar(CrearVentaEnvoltorio envoltorio);
    }
}
