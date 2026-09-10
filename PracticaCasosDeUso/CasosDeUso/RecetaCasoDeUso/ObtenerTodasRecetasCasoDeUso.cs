using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.RecetaCasosDeUso
{
    public class ObtenerTodasRecetasCasoDeUso : IObtenerTodasRecetasPuertoDeEntrada
    {
        private readonly IRecetaRepositorio _repositorio;
        private readonly IObtenerTodasRecetasPuertoDeSalida _presentador;

        public ObtenerTodasRecetasCasoDeUso(IRecetaRepositorio repositorio, IObtenerTodasRecetasPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar()
        {
            var respuesta = new ObtenerTodasRecetasEnvoltorio();
            var recetas = await _repositorio.ObtenerTodasRecetas();

            if (recetas == null || recetas.Count == 0)
            {
                await _presentador.Manejar(respuesta);
                return;
            }

            respuesta.Recetas = recetas.Select(r => new RecetaRespuestaDTO(
                r.Id,
                r.IdProducto,
                r.Producto?.Tipo ?? "",
                r.UnidadBase,
                r.CantidadBase,
                r.PermiteDocena,
                r.Ingredientes.Select(i => new IngredienteRespuestaDTO(
                    i.Id,
                    i.IdReceta,
                    i.Nombre,
                    i.Cantidad,
                    i.Unidad
                )).ToList()
            )).ToList();

            await _presentador.Manejar(respuesta);
        }
    }
}