using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada
{
    public interface IActualizarUnidadVentaPuertoDeEntrada
    {
        Task Manejar(ActualizarUnidadVentaDTO solicitud);
    }
}