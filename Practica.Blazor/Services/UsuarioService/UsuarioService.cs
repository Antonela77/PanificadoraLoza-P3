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

        // Crear usuario
        public async Task CrearAsync(CrearUsuarioSolicitudDTO usuario)
        {
            var httpResponse = await _http.PostAsJsonAsync(
                "/crear/usuario",
                usuario);

            var response = await httpResponse.Content
                .ReadFromJsonAsync<CrearUsuarioEnvoltorio>();

            // Si vino un error de validación
            if (response?.ErroresValidacion?.Any() == true)
            {
                throw new Exception(
                    response.ErroresValidacion.First().ErrorMessage);
            }

            // Si la API devolvió un error
            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new Exception(
                    response?.Mensaje ?? "Error al crear usuario.");
            }
        }

        // Obtener todos los usuarios
        public async Task<List<UsuarioRespuestaViewModel>> ObtenerTodosAsync()
        {
            var response = await _http.GetFromJsonAsync<ObtenerTodosUsuariosEnvoltorio>(
                "usuarios");

            if (response != null && response.Errores.Any())
            {
                throw new Exception(
                    $"Error de la API: {response.Errores.First().ErrorMessage}");
            }

            if (response?.Usuarios == null)
            {
                return new List<UsuarioRespuestaViewModel>();
            }

            return response.Usuarios.Select(dto => new UsuarioRespuestaViewModel
            {
                IdUsuario = dto.IdUsuario,
                NombreUsuario = dto.NombreUsuario,
                Correo = dto.Correo,
                IdRol = dto.IdRol,
                NombreRol = dto.NombreRol

            }).ToList();
        }

        // Obtener usuario por ID
        public async Task<UsuarioRespuestaViewModel> ObtenerPorIdAsync(int idUsuario)
        {
            var httpResponse = await _http.GetAsync($"usuario/{idUsuario}");

            var response = await httpResponse.Content
                .ReadFromJsonAsync<ObtenerUsuarioPorIdEnvoltorio>();

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new Exception(
                    response?.Mensaje
                    ?? $"Error al obtener el usuario {idUsuario} (código {(int)httpResponse.StatusCode}).");
            }

            if (response?.Usuario == null)
            {
                throw new Exception("Usuario no encontrado");
            }

            var dto = response.Usuario;

            return new UsuarioRespuestaViewModel
            {
                IdUsuario = dto.IdUsuario,
                NombreUsuario = dto.NombreUsuario,
                Correo = dto.Correo,
                IdRol = dto.IdRol,
                NombreRol = dto.NombreRol
            };
        }

        // Actualizar usuario
        public async Task ActualizarAsync(
            ActualizarUsuarioSolicitudDTO usuario)
        {
            var response = await _http.PutAsJsonAsync(
                "usuario/actualizar",
                usuario);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content
                    .ReadFromJsonAsync<ActualizarUsuarioEnvoltorio>();

                throw new Exception(
                    error?.Mensaje ?? "Error al actualizar usuario");
            }
        }

        // Eliminar usuario
        public async Task EliminarAsync(int id)
        {
            var httpResponse = await _http.PutAsync(
                $"usuario/borrar/{id}",
                null);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"Error al eliminar el usuario {id}");
            }
        }

        // Login
        public async Task<UsuarioRespuestaViewModel> LoginAsync(
            LoginSolicitudDTO solicitud)
        {
            var httpResponse = await _http.PostAsJsonAsync(
                "/usuario/login",
                solicitud);

            // Si la API devuelve error HTTP,
            // no intentamos leer JSON
            if (!httpResponse.IsSuccessStatusCode)
            {
                if (httpResponse.StatusCode ==
                    System.Net.HttpStatusCode.Unauthorized)
                {
                    throw new Exception(
                        "El correo o la contraseña son incorrectos.");
                }

                throw new Exception(
                    "Ocurrió un error al intentar iniciar sesión.");
            }

            var response = await httpResponse.Content
                .ReadFromJsonAsync<LoginEnvoltorio>();

            if (response?.Errores != null &&
                response.Errores.Any())
            {
                throw new Exception(
                    response.Errores.First().ErrorMessage);
            }

            if (response?.DatosLogin == null)
            {
                throw new Exception(
                    "No se pudo iniciar sesión.");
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