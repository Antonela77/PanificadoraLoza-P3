using PracticaReglasDeNegocio.DTOs.VentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.VentaControladores
{
    public interface ICrearVentaControlador
    {
        Task<CrearVentaEnvoltorio> CrearVenta(CrearVentaSolicitudDTO solicitud);
    }
}
