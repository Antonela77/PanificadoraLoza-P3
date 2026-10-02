using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Security.Claims;

namespace Practica.Blazor.Auth
{
    public class ProveedorAutenticacion : AuthenticationStateProvider
    {
        private readonly SesionUsuario _sesion;
        private readonly IJSRuntime _js;

        public ProveedorAutenticacion(SesionUsuario sesion, IJSRuntime js)
        {
            _sesion = sesion;
            _js = js;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            // Si ya está logueado en memoria, devolvé el estado
            if (_sesion.EstaLogueado)
                return CrearEstado();

            // Intentá restaurar desde localStorage
            try
            {
                var token = await _js.InvokeAsync<string>("localStorage.getItem", "token");
                if (string.IsNullOrEmpty(token))
                {
                    var anonimo = new ClaimsPrincipal(new ClaimsIdentity());
                    return new AuthenticationState(anonimo);
                }

                _sesion.Token = token;
                _sesion.NombreUsuario = await _js.InvokeAsync<string>("localStorage.getItem", "nombreUsuario");
                _sesion.Correo = await _js.InvokeAsync<string>("localStorage.getItem", "correo");
                _sesion.IdRol = int.Parse(await _js.InvokeAsync<string>("localStorage.getItem", "idRol"));
                _sesion.NombreRol = await _js.InvokeAsync<string>("localStorage.getItem", "nombreRol");
                _sesion.IdUsuario = int.Parse(await _js.InvokeAsync<string>("localStorage.getItem", "idUsuario"));
                _sesion.EstaLogueado = true;

                return CrearEstado();
            }
            catch
            {
                var anonimo = new ClaimsPrincipal(new ClaimsIdentity());
                return new AuthenticationState(anonimo);
            }
        }

        private AuthenticationState CrearEstado()
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, _sesion.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, _sesion.NombreUsuario),
                new Claim(ClaimTypes.Email, _sesion.Correo),
                new Claim(ClaimTypes.Role, _sesion.NombreRol)
            };

            var identidad = new ClaimsIdentity(claims, "jwt");
            var usuario = new ClaimsPrincipal(identidad);
            return new AuthenticationState(usuario);
        }

        public async Task Login(SesionUsuario datos)
        {
            _sesion.IdUsuario = datos.IdUsuario;
            _sesion.NombreUsuario = datos.NombreUsuario;
            _sesion.Correo = datos.Correo;
            _sesion.IdRol = datos.IdRol;
            _sesion.NombreRol = datos.NombreRol;
            _sesion.Token = datos.Token;
            _sesion.EstaLogueado = true;

            var estado = CrearEstado();
            NotifyAuthenticationStateChanged(Task.FromResult(estado));
            await Task.Delay(50);
        }

        public async Task Logout()
        {
            _sesion.EstaLogueado = false;
            _sesion.Token = null;

            await _js.InvokeVoidAsync("localStorage.removeItem", "token");
            await _js.InvokeVoidAsync("localStorage.removeItem", "nombreUsuario");
            await _js.InvokeVoidAsync("localStorage.removeItem", "correo");
            await _js.InvokeVoidAsync("localStorage.removeItem", "idRol");
            await _js.InvokeVoidAsync("localStorage.removeItem", "nombreRol");
            await _js.InvokeVoidAsync("localStorage.removeItem", "idUsuario");

            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
    }
}