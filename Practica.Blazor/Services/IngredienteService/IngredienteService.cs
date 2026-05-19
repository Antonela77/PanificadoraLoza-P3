using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using System.Net.Http.Json;

namespace Practica.Blazor.Services.IngredienteService
{
    public class IngredienteService : IIngredienteService
    {
        private readonly HttpClient _http;

        public IngredienteService(HttpClient http)
        {
            _http = http;
        }

        public async Task CrearAsync(CrearIngredienteSolicitudDTO solicitud)
        {
            var httpResponse = await _http.PostAsJsonAsync("/crear/ingrediente", solicitud);
            var response = await httpResponse.Content.ReadFromJsonAsync<CrearIngredienteEnvoltorio>();

            if (response?.ErroresValidacion?.Any() == true)
                throw new Exception(response.ErroresValidacion.First().ErrorMessage);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor al crear el ingrediente.");
        }

        public async Task ActualizarAsync(ActualizarIngredienteSolicitudDTO solicitud)
        {
            var httpResponse = await _http.PutAsJsonAsync("/ingrediente/actualizar", solicitud);
            var response = await httpResponse.Content.ReadFromJsonAsync<ActualizarIngredienteEnvoltorio>();

            if (response?.Errores?.Any() == true)
                throw new Exception(response.Errores.First().ErrorMessage);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor al actualizar el ingrediente.");
        }

        public async Task EliminarAsync(int idIngrediente)
        {
            var httpResponse = await _http.PutAsync($"/ingrediente/borrar/{idIngrediente}", null);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception($"Error al eliminar el ingrediente {idIngrediente}.");
        }
    }
}