using PracticaReglasDeNegocio.DTOs.VentaDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada
{
    public interface ICrearVentaPuertoDeEntrada
    {
        Task Manejar(CrearVentaSolicitudDTO solicitud);
    }
}
