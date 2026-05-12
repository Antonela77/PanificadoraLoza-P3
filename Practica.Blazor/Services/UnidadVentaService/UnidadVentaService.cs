using Practica.Blazor.ViewModels.UnidadVentaViewModels;
using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using System.Net.Http.Json;

namespace Practica.Blazor.Services.UnidadVentaService
{
    public class UnidadVentaService : IUnidadVentaService
    {
        private readonly HttpClient _http;

        public UnidadVentaService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<UnidadVentaRespuestaViewModel>> ObtenerPorTipoProductoAsync(int idTipoProducto)
        {
            var response = await _http.GetFromJsonAsync<UnidadVentaObtenerEnvoltorio>(
                $"/unidadventa/porproducto/{idTipoProducto}");

            if (response == null)
                return new List<UnidadVentaRespuestaViewModel>();

            if (response.Errores.Any())
                throw new Exception(response.Errores.First().ErrorMessage);

            return response.Unidades.Select(u => new UnidadVentaRespuestaViewModel
            {
                IdUnidadVenta = u.IdUnidadVenta,
                IdTipoProducto = u.IdTipoProducto,
                NombreProducto = u.NombreProducto,
                Unidad = u.Unidad,
                Precio = u.Precio
            }).ToList();
        }

        public async Task CrearAsync(CrearUnidadVentaDTO dto)
        {
            var httpResponse = await _http.PostAsJsonAsync("/unidadventa/crear", dto);
            var result = await httpResponse.Content.ReadFromJsonAsync<UnidadVentaCrearEnvoltorio>();

            if (result?.ErroresValidacion?.Any() == true)
                throw new Exception(result.ErroresValidacion.First().ErrorMessage);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor al crear la unidad de venta.");
        }

        public async Task ActualizarAsync(ActualizarUnidadVentaDTO dto)
        {
            var httpResponse = await _http.PutAsJsonAsync("/unidadventa/actualizar", dto);
            var result = await httpResponse.Content.ReadFromJsonAsync<UnidadVentaActualizarEnvoltorio>();

            if (result?.ErroresValidacion?.Any() == true)
                throw new Exception(result.ErroresValidacion.First().ErrorMessage);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor al actualizar la unidad de venta.");
        }

        public async Task EliminarAsync(int idUnidadVenta)
        {
            var httpResponse = await _http.PutAsync($"/unidadventa/borrar/{idUnidadVenta}", null);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error al eliminar la unidad de venta.");
        }

    }
}