using PracticaReglasDeNegocio.DTOs.VentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.VentaControladores
{
    public interface IEditarVentaControlador
    {
        Task<EditarVentaEnvoltorio> EditarVenta(EditarVentaSolicitudDTO solicitud);
    }
}
