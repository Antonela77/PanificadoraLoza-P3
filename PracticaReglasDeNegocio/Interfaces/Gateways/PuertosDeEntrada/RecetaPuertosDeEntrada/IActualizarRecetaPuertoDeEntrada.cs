using PracticaReglasDeNegocio.DTOs.RecetaDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada
{
    public interface IActualizarRecetaPuertoDeEntrada
    {
        Task Manejar(ActualizarRecetaSolicitudDTO solicitud);
    }
}