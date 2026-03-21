using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;

namespace PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores
{
    public interface ICrearTipoProductoControlador
    {
        Task<CrearTipoProductoEnvoltorio> CrearTipoProducto(CrearTipoProductoSolicitudDTO crearTipoProductoSolicitud);
        //define un método asíncrono (task) que recibe un dto con los datos y devuelve un envoltorio con la respuesta

    }
}
