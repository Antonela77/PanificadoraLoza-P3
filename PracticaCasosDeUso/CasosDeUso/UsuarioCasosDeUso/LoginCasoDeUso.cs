using PracticaReglasDeNegocio.DTOs.UsuarioDTO;
using PracticaReglasDeNegocio.DTOs.UsuarioDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using PracticaReglasDeNegocio.Interfaces.Seguridad;

public class LoginCasoDeUso : ILoginPuertoDeEntrada
{
    private readonly IUsuarioRepositorio _repositorio;
    private readonly ILoginPuertoDeSalida _presentador;
    private readonly IJwtServicio _jwtServicio;

    public LoginCasoDeUso(IUsuarioRepositorio repositorio, ILoginPuertoDeSalida presentador, IJwtServicio jwtServicio)
    {
        _repositorio = repositorio;
        _presentador = presentador;
        _jwtServicio = jwtServicio;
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

        var token = _jwtServicio.GenerarToken(usuario);

        envoltorio.DatosLogin = new LoginRespuestaDTO(
            usuario.Id,
            usuario.NombreUsuario,
            usuario.Correo,
            usuario.IdRol,
            token,
            usuario.Rol?.Nombre ?? "Empleado"
        );
        envoltorio.Mensaje = "Login exitoso";
        await _presentador.Manejar(envoltorio);
    }
}