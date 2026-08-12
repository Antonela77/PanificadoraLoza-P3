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
    public class ActualizarUsuarioCasoDeUso : IActualizarUsuarioPuertoDeEntrada
    {
        private readonly IUsuarioRepositorio _repositorio;
        private readonly IActualizarUsuarioPuertoDeSalida _presentador;

        public ActualizarUsuarioCasoDeUso(IUsuarioRepositorio repositorio, IActualizarUsuarioPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(ActualizarUsuarioSolicitudDTO solicitud)
        {
            var envoltorio = new ActualizarUsuarioEnvoltorio();
            var usuario = await _repositorio.ObtenerUsuarioPorId(solicitud.IdUsuario);

            if (usuario == null || usuario.Borrado)
            {
                envoltorio.Errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdUsuario",
                    ErrorMessage = "Usuario no encontrado"
                });
                envoltorio.Mensaje = "Usuario no encontrado";
                await _presentador.Manejar(envoltorio);
                return;
            }

            if (solicitud.NombreUsuario != null) usuario.NombreUsuario = solicitud.NombreUsuario;
            if (solicitud.Correo != null) usuario.Correo = solicitud.Correo;
            if (solicitud.Contraseña != null) usuario.Contraseña = BCrypt.Net.BCrypt.HashPassword(solicitud.Contraseña);
            if (solicitud.IdRol != null) usuario.IdRol = solicitud.IdRol.Value;
            usuario.FechaActualizado = DateTime.UtcNow;

            await _repositorio.ActualizarUsuario(usuario);
            await _repositorio.GuardarCambios();

            envoltorio.Mensaje = "Usuario actualizado correctamente";
            await _presentador.Manejar(envoltorio);
        }
    }
}