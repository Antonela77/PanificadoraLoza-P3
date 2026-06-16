using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada
{
    public interface ICrearUnidadVentaPuertoDeEntrada
    {
        Task Manejar(CrearUnidadVentaDTO solicitud);
    }
}