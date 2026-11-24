using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida
{
    public interface IEditarVentaPuertoDeSalida
    {
        EditarVentaEnvoltorio VentaEditada { get; }
        Task Manejar(EditarVentaEnvoltorio envoltorio);
    }
}
