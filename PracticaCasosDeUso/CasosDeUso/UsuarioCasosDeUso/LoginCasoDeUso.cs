using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.DTOs.UsuarioDTO;
using PracticaReglasDeNegocio.DTOs.UsuarioDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.UsuarioCasosDeUso
{
    public class LoginCasoDeUso : ILoginPuertoDeEntrada
    {
        private readonly IUsuarioRepositorio _repositorio;
        private readonly ILoginPuertoDeSalida _presentador;

        public LoginCasoDeUso(IUsuarioRepositorio repositorio, ILoginPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(LoginSolicitudDTO solicitud)
        {
            var envoltorio = new LoginEnvoltorio();
            var usuario = await _repositorio.ObtenerUsuarioPorCorreo(solicitud.Correo);

            if (usuario == null || usuario.Borrado || !BCrypt.Net.BCrypt.Verify(solicitud.Contraseña, usuario.Contraseña))
            {
                envoltorio.Errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Credenciales",
                    ErrorMessage = "Correo o contraseña incorrectos"
                });
                envoltorio.Mensaje = "Correo o contraseña incorrectos";
                await _presentador.Manejar(envoltorio);
                return;
            }

            envoltorio.DatosLogin = new LoginRespuestaDTO(
                usuario.Id,
                usuario.NombreUsuario,
                usuario.Correo,
                usuario.IdRol,
                "TOKEN_PENDIENTE"
            );
            envoltorio.Mensaje = "Login exitoso";
            await _presentador.Manejar(envoltorio);
        }
    }
}