using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada
{
    public interface IGuardarProductoPuertoDeEntrada
    {
        Task Manejar(GuardarProductoSolicitudDTO solicitud);
    }
}
