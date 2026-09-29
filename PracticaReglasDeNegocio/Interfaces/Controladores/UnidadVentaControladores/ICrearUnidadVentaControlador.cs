using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.UnidadVentaControladores
{
    public interface ICrearUnidadVentaControlador
    {
        Task<UnidadVentaCrearEnvoltorio> CrearUnidadVenta(CrearUnidadVentaDTO dto);
    }
}