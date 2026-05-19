using PracticaReglasDeNegocio.DTOs.RecetaDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada
{
    public interface ICrearIngredientePuertoDeEntrada
    {
        Task Manejar(CrearIngredienteSolicitudDTO solicitud);
    }
}