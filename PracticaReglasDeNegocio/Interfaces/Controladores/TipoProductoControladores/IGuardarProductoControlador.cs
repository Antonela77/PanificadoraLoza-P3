using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores
{
    public interface IGuardarProductoControlador
    {
        Task<GuardarProductoEnvoltorio> GuardarProducto(GuardarProductoSolicitudDTO solicitud);
    }
}
