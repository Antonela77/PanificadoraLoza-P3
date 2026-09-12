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
    public class ObtenerUsuarioPorIdCasoDeUso : IObtenerUsuarioPorIdPuertoDeEntrada
    {
        private readonly IUsuarioRepositorio _repositorio;
        private readonly IObtenerUsuarioPorIdPuertoDeSalida _presentador;

        public ObtenerUsuarioPorIdCasoDeUso(IUsuarioRepositorio repositorio, IObtenerUsuarioPorIdPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(int idUsuario)
        {
            var envoltorio = new ObtenerUsuarioPorIdEnvoltorio();
            var usuario = await _repositorio.ObtenerUsuarioPorId(idUsuario);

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

            envoltorio.Usuario = new UsuarioRespuestaDTO(usuario.Id, usuario.NombreUsuario, usuario.Correo, usuario.IdRol, usuario.Rol.Nombre);
            envoltorio.Mensaje = "Usuario obtenido correctamente";
            await _presentador.Manejar(envoltorio);
        }
    }
}