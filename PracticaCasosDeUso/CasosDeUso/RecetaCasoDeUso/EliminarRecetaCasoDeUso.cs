using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.RecetaCasosDeUso
{
    public class EliminarRecetaCasoDeUso : IEliminarRecetaPuertoDeEntrada
    {
        private readonly IRecetaRepositorio _repositorio;
        private readonly IEliminarRecetaPuertoDeSalida _presentador;

        public EliminarRecetaCasoDeUso(IRecetaRepositorio repositorio, IEliminarRecetaPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(int idReceta)
        {
            var respuesta = new EliminarRecetaEnvoltorio();

            if (idReceta <= 0)
            {
                respuesta.Mensaje = "Id de receta inválido.";
                await _presentador.Manejar(respuesta);
                return;
            }

            var receta = await _repositorio.ObtenerRecetaPorId(idReceta);
            if (receta == null)
            {
                respuesta.Mensaje = "La receta no existe o ya fue eliminada.";
                await _presentador.Manejar(respuesta);
                return;
            }

            await _repositorio.BorrarReceta(idReceta);
            await _repositorio.GuardarCambios();

            respuesta.IdRecetaEliminada = idReceta;
            respuesta.Mensaje = "Receta eliminada correctamente.";
            await _presentador.Manejar(respuesta);
        }
    }
}