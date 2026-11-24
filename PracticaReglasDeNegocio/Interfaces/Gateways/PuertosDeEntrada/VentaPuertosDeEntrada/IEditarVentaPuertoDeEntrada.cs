using PracticaReglasDeNegocio.DTOs.VentaDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada
{
    public interface IEditarVentaPuertoDeEntrada
    {
        Task Manejar(EditarVentaSolicitudDTO solicitud);
    }
}
