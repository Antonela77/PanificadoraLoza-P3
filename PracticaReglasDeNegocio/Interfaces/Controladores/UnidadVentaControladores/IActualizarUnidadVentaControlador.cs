using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.UnidadVentaControladores
{
    public interface IActualizarUnidadVentaControlador
    {
        Task<UnidadVentaActualizarEnvoltorio> ActualizarUnidadVenta(ActualizarUnidadVentaDTO dto);
    }
}