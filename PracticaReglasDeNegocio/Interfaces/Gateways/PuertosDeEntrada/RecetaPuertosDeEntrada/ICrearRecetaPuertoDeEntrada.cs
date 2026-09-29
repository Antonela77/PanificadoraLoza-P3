using PracticaReglasDeNegocio.DTOs.RecetaDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada
{
    public interface ICrearRecetaPuertoDeEntrada
    {
        Task Manejar(CrearRecetaSolicitudDTO solicitud);
    }
}