using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.RecetaCasosDeUso
{
    public class EliminarIngredienteCasoDeUso : IEliminarIngredientePuertoDeEntrada
    {
        private readonly IRecetaRepositorio _repositorio;
        private readonly IEliminarIngredientePuertoDeSalida _presentador;

        public EliminarIngredienteCasoDeUso(IRecetaRepositorio repositorio, IEliminarIngredientePuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(int idIngrediente)
        {
            var respuesta = new EliminarIngredienteEnvoltorio();

            if (idIngrediente <= 0)
            {
                respuesta.Mensaje = "Id de ingrediente inválido.";
                await _presentador.Manejar(respuesta);
                return;
            }

            var ingrediente = await _repositorio.ObtenerIngredientePorId(idIngrediente);
            if (ingrediente == null)
            {
                respuesta.Mensaje = "El ingrediente no existe o ya fue eliminado.";
                await _presentador.Manejar(respuesta);
                return;
            }

            await _repositorio.BorrarIngrediente(idIngrediente);
            await _repositorio.GuardarCambios();

            respuesta.IdIngredienteEliminado = idIngrediente;
            respuesta.Mensaje = "Ingrediente eliminado correctamente.";
            await _presentador.Manejar(respuesta);
        }
    }
}