namespace Practica.Blazor.Services.UsuarioService;

using Practica.Blazor.ViewModels.UsuarioViewModels;
using PracticaReglasDeNegocio.DTOs.UsuarioDTO;

public interface IUsuarioService
{
    Task<List<UsuarioRespuestaViewModel>> ObtenerTodosAsync();

    Task<UsuarioRespuestaViewModel> ObtenerPorIdAsync(int idUsuario);

    Task CrearAsync(CrearUsuarioSolicitudDTO usuario);

    Task ActualizarAsync(ActualizarUsuarioSolicitudDTO usuario);

    Task EliminarAsync(int id);

    Task<UsuarioRespuestaViewModel> LoginAsync(LoginSolicitudDTO solicitud);
}