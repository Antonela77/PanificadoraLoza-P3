using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida
{
    public interface IGuardarProductoPuertoDeSalida
    {
        GuardarProductoEnvoltorio ProductoGuardado { get; }
        Task Manejar(GuardarProductoEnvoltorio envoltorio);
    }
}
