using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.RecetaCasosDeUso
{
    public class ObtenerRecetaPorIdCasoDeUso : IObtenerRecetaPorIdPuertoDeEntrada
    {
        private readonly IRecetaRepositorio _repositorio;
        private readonly IObtenerRecetaPorIdPuertoDeSalida _presentador;

        public ObtenerRecetaPorIdCasoDeUso(IRecetaRepositorio repositorio, IObtenerRecetaPorIdPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(int idReceta)
        {
            var respuesta = new ObtenerRecetaPorIdEnvoltorio();
            var receta = await _repositorio.ObtenerRecetaPorId(idReceta);

            if (receta == null)
            {
                respuesta.ErroresValidacion.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdReceta",
                    ErrorMessage = "La receta no existe o fue eliminada."
                });
                await _presentador.Manejar(respuesta);
                return;
            }

            respuesta.Receta = new RecetaRespuestaDTO(
                receta.Id,
                receta.IdProducto,
                receta.Producto?.Tipo ?? "",
                receta.UnidadBase,
                receta.CantidadBase,
                receta.PermiteDocena,
                receta.Ingredientes.Select(i => new IngredienteRespuestaDTO(
                    i.Id,
                    i.IdReceta,
                    i.Nombre,
                    i.Cantidad,
                    i.Unidad
                )).ToList()
            );

            await _presentador.Manejar(respuesta);
        }
    }
}