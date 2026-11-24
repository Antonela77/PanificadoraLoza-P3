using Practica.Blazor.ViewModels.TipoProductoViewModels;
using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using System.Net.Http.Json;

namespace Practica.Blazor.Services.TipoProductoService
{
    public class TipoProductoService : ITipoProductoService
    {
        private readonly HttpClient _http;

        public TipoProductoService(HttpClient http)
        {
            _http = http;
        }

        public async Task CrearAsync(CrearTipoProductoSolicitudDTO tipoProducto)
        {
            var httpResponse = await _http.PostAsJsonAsync("/crear/tipoproducto", tipoProducto);
            var response = await httpResponse.Content.ReadFromJsonAsync<CrearTipoProductoEnvoltorio>();

            if (response?.ErroresValidacion?.Any() == true)
                throw new Exception(response.ErroresValidacion.First().ErrorMessage);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor.");
        }

        public async Task<List<TipoProductoRespuestaViewModel>> ObtenerTodosAsync()
        {
            var response = await _http.GetFromJsonAsync<ObtenerTodosTipoProductoEnvoltorio>("/tiposproductos");

            if (response != null && response.Errores.Any())
                throw new Exception($"Error de la API: {response.Errores.First().ErrorMessage}");

            if (response?.TiposProductos == null)
                return new List<TipoProductoRespuestaViewModel>();

            return response.TiposProductos.Select(dto => new TipoProductoRespuestaViewModel
            {
                IdTipoProducto = dto.IdTipoProducto,
                TipoProducto = dto.TipoProd,
                Descripcion = dto.Descripcion,
                CantidadUnidades = dto.CantidadUnidades  // <-- línea que faltaba
            }).ToList();
        }

        public async Task<TipoProductoRespuestaViewModel> ObtenerPorIdAsync(int idTipoProducto)
        {
            var response = await _http.GetFromJsonAsync<ObtenerTipoProductoPorIdEnvoltorio>($"tipoproducto/{idTipoProducto}");

            if (response != null && response.ErroresValidacion.Any())
                throw new Exception($"Error de la API: {response.ErroresValidacion.First().ErrorMessage}");

            if (response?.TipoProducto == null)
                throw new Exception("Tipo de producto no encontrado");

            var dto = response.TipoProducto;
            return new TipoProductoRespuestaViewModel
            {
                IdTipoProducto = dto.IdTipoProducto,
                TipoProducto = dto.TipoProd,
                Descripcion = dto.Descripcion
            };
        }

        public async Task ActualizarAsync(int id, ActualizarTipoProductoSolicitud tipoProducto)
        {
            var httpResponse = await _http.PutAsJsonAsync("/tipoproducto/actualizar", tipoProducto);
            var response = await httpResponse.Content.ReadFromJsonAsync<ActualizarTipoProductoEnvoltorio>();

            if (response?.Errores?.Any() == true)
                throw new Exception(response.Errores.First().ErrorMessage);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor al actualizar el tipo de producto.");
        }

        public async Task EliminarAsync(int id)
        {
            var httpResponse = await _http.PutAsync($"tipoproducto/borrar/{id}", null);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception($"Error al eliminar el tipo de producto {id}");
        }
        public async Task<int> GuardarProductoCompletoAsync(GuardarProductoSolicitudDTO solicitud)
        {
            var resp = await _http.PostAsJsonAsync("/producto/guardar", solicitud);
            var env = await resp.Content.ReadFromJsonAsync<GuardarProductoEnvoltorio>();
            if (env?.ErroresValidacion?.Any() == true)
                throw new Exception(env.ErroresValidacion.First().ErrorMessage);
            if (!resp.IsSuccessStatusCode || env == null)
                throw new Exception("Error del servidor al guardar el producto.");
            return env.IdTipoProducto;
        }
    }
}