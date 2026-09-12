using Practica.Blazor.ViewModels.UsuarioViewModels;
using PracticaReglasDeNegocio.DTOs.UsuarioDTO;

namespace Practica.Blazor.Services.UsuarioService
{
    public interface IUsuarioService
    {
        Task<UsuarioRespuestaViewModel> LoginAsync(LoginSolicitudDTO solicitud);
    }
}