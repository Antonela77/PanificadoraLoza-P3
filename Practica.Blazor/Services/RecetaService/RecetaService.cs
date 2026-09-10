using Practica.Blazor.ViewModels.RecetaViewModels;
using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using System.Net.Http.Json;

namespace Practica.Blazor.Services.RecetaService
{
    public class RecetaService : IRecetaService
    {
        private readonly HttpClient _http;

        public RecetaService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<RecetaRespuestaViewModel>> ObtenerTodasAsync()
        {
            var response = await _http.GetFromJsonAsync<ObtenerTodasRecetasEnvoltorio>("/recetas");

            if (response != null && response.Errores.Any())
                throw new Exception($"Error de la API: {response.Errores.First().ErrorMessage}");

            if (response?.Recetas == null)
                return new List<RecetaRespuestaViewModel>();

            return response.Recetas.Select(dto => new RecetaRespuestaViewModel
            {
                IdReceta = dto.IdReceta,
                IdProducto = dto.IdProducto,
                NombreProducto = dto.NombreProducto,
                UnidadBase = dto.UnidadBase,
                CantidadBase = dto.CantidadBase,
                PermiteDocena = dto.PermiteDocena,
                Ingredientes = dto.Ingredientes.Select(i => new IngredienteRespuestaViewModel
                {
                    IdIngrediente = i.IdIngrediente,
                    IdReceta = i.IdReceta,
                    Nombre = i.Nombre,
                    Cantidad = i.Cantidad,
                    Unidad = i.Unidad
                }).ToList()
            }).ToList();
        }

        public async Task<RecetaRespuestaViewModel> ObtenerPorIdAsync(int idReceta)
        {
            var response = await _http.GetFromJsonAsync<ObtenerRecetaPorIdEnvoltorio>($"/receta/{idReceta}");

            if (response != null && response.ErroresValidacion.Any())
                throw new Exception($"Error de la API: {response.ErroresValidacion.First().ErrorMessage}");

            if (response?.Receta == null)
                throw new Exception("Receta no encontrada.");

            var dto = response.Receta;
            return new RecetaRespuestaViewModel
            {
                IdReceta = dto.IdReceta,
                IdProducto = dto.IdProducto,
                NombreProducto = dto.NombreProducto,
                UnidadBase = dto.UnidadBase,
                CantidadBase = dto.CantidadBase,
                PermiteDocena = dto.PermiteDocena,
                Ingredientes = dto.Ingredientes.Select(i => new IngredienteRespuestaViewModel
                {
                    IdIngrediente = i.IdIngrediente,
                    IdReceta = i.IdReceta,
                    Nombre = i.Nombre,
                    Cantidad = i.Cantidad,
                    Unidad = i.Unidad
                }).ToList()
            };
        }

        public async Task CrearAsync(CrearRecetaSolicitudDTO solicitud)
        {
            var httpResponse = await _http.PostAsJsonAsync("/crear/receta", solicitud);
            var response = await httpResponse.Content.ReadFromJsonAsync<CrearRecetaEnvoltorio>();

            if (response?.ErroresValidacion?.Any() == true)
                throw new Exception(response.ErroresValidacion.First().ErrorMessage);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor al crear la receta.");
        }

        public async Task ActualizarAsync(ActualizarRecetaSolicitudDTO solicitud)
        {
            var httpResponse = await _http.PutAsJsonAsync("/receta/actualizar", solicitud);
            var response = await httpResponse.Content.ReadFromJsonAsync<ActualizarRecetaEnvoltorio>();

            if (response?.Errores?.Any() == true)
                throw new Exception(response.Errores.First().ErrorMessage);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor al actualizar la receta.");
        }

        public async Task EliminarAsync(int idReceta)
        {
            var httpResponse = await _http.PutAsync($"/receta/borrar/{idReceta}", null);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception($"Error al eliminar la receta {idReceta}.");
        }
    }
}