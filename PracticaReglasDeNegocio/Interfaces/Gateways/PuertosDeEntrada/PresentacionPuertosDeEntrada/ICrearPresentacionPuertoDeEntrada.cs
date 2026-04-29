using PracticaReglasDeNegocio.DTOs.PresentacionDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PresentacionPuertosDeEntrada
{
    public interface ICrearPresentacionPuertoDeEntrada
    {
        Task Manejar(CrearPresentacionDTO solicitud);
    }
}