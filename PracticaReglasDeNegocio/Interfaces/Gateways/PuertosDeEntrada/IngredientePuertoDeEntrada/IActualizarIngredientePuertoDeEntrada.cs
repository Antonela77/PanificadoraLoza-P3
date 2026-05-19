using PracticaReglasDeNegocio.DTOs.RecetaDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada
{
    public interface IActualizarIngredientePuertoDeEntrada
    {
        Task Manejar(ActualizarIngredienteSolicitudDTO solicitud);
    }
}