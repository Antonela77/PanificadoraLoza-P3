using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.DTOs.UsuarioDTO;
using PracticaReglasDeNegocio.DTOs.UsuarioDTOs;
using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.UsuarioCasosDeUso
{
    public class ObtenerTodosUsuariosCasoDeUso : IObtenerTodosUsuariosPuertoDeEntrada
    {
        private readonly IUsuarioRepositorio _repositorio;
        private readonly IObtenerTodosUsuariosPuertoDeSalida _presentador;

        public ObtenerTodosUsuariosCasoDeUso(IUsuarioRepositorio repositorio, IObtenerTodosUsuariosPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar()
        {
            var envoltorio = new ObtenerTodosUsuariosEnvoltorio();
            var usuarios = await _repositorio.ObtenerTodosUsuarios();

            envoltorio.Usuarios = usuarios.Select(u =>
                new UsuarioRespuestaDTO(u.Id, u.NombreUsuario, u.Correo, u.IdRol, u.Rol.Nombre)
            ).ToList();
            envoltorio.Mensaje = "Usuarios obtenidos correctamente";
            await _presentador.Manejar(envoltorio);
        }
    }
}