using PracticaReglasDeNegocio.DTOs.VentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.VentaControladores
{
    public interface IEliminarVentaControlador
    {
        Task<EliminarVentaEnvoltorio> EliminarVenta(EliminarVentaSolicitudDTO solicitud);
    }
}
