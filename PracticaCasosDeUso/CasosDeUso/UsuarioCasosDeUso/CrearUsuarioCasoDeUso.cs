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
    public class CrearUsuarioCasoDeUso : ICrearUsuarioPuertoDeEntrada
    {
        private readonly IUsuarioRepositorio _repositorio;
        private readonly ICrearUsuarioPuertoDeSalida _presentador;

        public CrearUsuarioCasoDeUso(IUsuarioRepositorio repositorio, ICrearUsuarioPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(CrearUsuarioSolicitudDTO solicitud)
        {
            var envoltorio = new CrearUsuarioEnvoltorio();

            if (await _repositorio.ExisteCorreo(solicitud.Correo))
            {
                envoltorio.Errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Correo",
                    ErrorMessage = "El correo ya está registrado"
                });
                envoltorio.Mensaje = "El correo ya está registrado";
                await _presentador.Manejar(envoltorio);
                return;
            }

            var usuario = new Usuarios
            {
                NombreUsuario = solicitud.NombreUsuario,
                Correo = solicitud.Correo,
                Contraseña = BCrypt.Net.BCrypt.HashPassword(solicitud.Contraseña),
                IdRol = solicitud.IdRol,
                FechaCreado = DateTime.UtcNow,
                FechaActualizado = DateTime.UtcNow,
                Borrado = false
            };
            if (solicitud.IdRol == 1)
            {
                var existeAdmin = await _repositorio.ExisteAdmin();
                if (existeAdmin)
                {
                    envoltorio.Errores.Add(new ValidacionErrorDTO
                    {
                        PropertyName = "IdRol",
                        ErrorMessage = "Ya existe un administrador"
                    });
                    envoltorio.Mensaje = "Ya existe un administrador";
                    await _presentador.Manejar(envoltorio);
                    return;
                }
            }
            await _repositorio.CrearUsuario(usuario);
            await _repositorio.GuardarCambios();

            envoltorio.IdUsuario = usuario.Id;
            envoltorio.Mensaje = "Usuario creado correctamente";
            await _presentador.Manejar(envoltorio);
        }
    }
}