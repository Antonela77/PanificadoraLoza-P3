using Practica.Blazor.ViewModels.UsuarioViewModels;
using PracticaReglasDeNegocio.DTOs.UsuarioDTO;
using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using System.Net.Http.Json;

namespace Practica.Blazor.Services.UsuarioService
{
    public class UsuarioService : IUsuarioService
    {
        private readonly HttpClient _http;

        public UsuarioService(HttpClient http)
        {
            _http = http;
        }

        public async Task<UsuarioRespuestaViewModel> LoginAsync(LoginSolicitudDTO solicitud)
        {
            var httpResponse = await _http.PostAsJsonAsync("/usuario/login", solicitud);

            // Si la API devuelve error HTTP, no intentamos leer JSON
            if (!httpResponse.IsSuccessStatusCode)
            {
                if (httpResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    throw new Exception("El correo o la contraseña son incorrectos.");
                }

                throw new Exception("Ocurrió un error al intentar iniciar sesión.");
            }

            var response = await httpResponse.Content.ReadFromJsonAsync<LoginEnvoltorio>();

            if (response?.Errores != null && response.Errores.Any())
            {
                throw new Exception(response.Errores.First().ErrorMessage);
            }

            if (response?.DatosLogin == null)
            {
                throw new Exception("No se pudo iniciar sesión.");
            }

            var datos = response.DatosLogin;

            return new UsuarioRespuestaViewModel
            {
                IdUsuario = datos.IdUsuario,
                NombreUsuario = datos.NombreUsuario,
                Correo = datos.Correo,
                IdRol = datos.IdRol,
                NombreRol = datos.NombreRol,
                Token = datos.Token
            };
        }
    }
}