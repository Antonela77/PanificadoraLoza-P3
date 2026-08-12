using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.UsuarioEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.UsuarioCasosDeUso
{
    public class BorrarUsuarioCasoDeUso : IBorrarUsuarioPuertoDeEntrada
    {
        private readonly IUsuarioRepositorio _repositorio;
        private readonly IBorrarUsuarioPuertoDeSalida _presentador;

        public BorrarUsuarioCasoDeUso(IUsuarioRepositorio repositorio, IBorrarUsuarioPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(int idUsuario)
        {
            var envoltorio = new BorrarUsuarioEnvoltorio();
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

            await _repositorio.BorrarUsuario(idUsuario);
            await _repositorio.GuardarCambios();

            envoltorio.Mensaje = "Usuario borrado correctamente";
            await _presentador.Manejar(envoltorio);
        }
    }
}