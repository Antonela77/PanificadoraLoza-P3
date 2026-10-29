using PracticaReglasDeNegocio.DTOs.VentaDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada
{
    public interface IEliminarVentaPuertoDeEntrada
    {
        Task Manejar(EliminarVentaSolicitudDTO solicitud);
    }
}
