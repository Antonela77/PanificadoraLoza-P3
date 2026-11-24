using Practica.Blazor.ViewModels.VentaViewModels;
using PracticaReglasDeNegocio.DTOs.VentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using System.Net.Http.Json;

namespace Practica.Blazor.Services.VentaService
{
    public class VentaService : IVentaService
    {
        private readonly HttpClient _http;

        public VentaService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<VentaRespuestaViewModel>> ObtenerTodasAsync()
        {
            var response = await _http.GetFromJsonAsync<ObtenerTodasVentasEnvoltorio>("/ventas");

            if (response != null && response.ErroresValidacion.Any())
                throw new Exception($"Error de la API: {response.ErroresValidacion.First().ErrorMessage}");

            if (response?.Ventas == null)
                return new List<VentaRespuestaViewModel>();

            return response.Ventas.Select(MapearVenta).ToList();
        }

        public async Task<VentaRespuestaViewModel> ObtenerPorIdAsync(int idVenta)
        {
            var response = await _http.GetFromJsonAsync<ObtenerVentaPorIdEnvoltorio>($"/venta/{idVenta}");

            if (response != null && response.ErroresValidacion.Any())
                throw new Exception(response.ErroresValidacion.First().ErrorMessage);

            if (response?.Venta == null)
                throw new Exception("Venta no encontrada.");

            return MapearVenta(response.Venta);
        }

        public async Task<int> CrearAsync(CrearVentaSolicitudDTO solicitud)
        {
            var httpResponse = await _http.PostAsJsonAsync("/crear/venta", solicitud);
            var response = await httpResponse.Content.ReadFromJsonAsync<CrearVentaEnvoltorio>();

            if (response?.ErroresValidacion?.Any() == true)
                throw new Exception(response.ErroresValidacion.First().ErrorMessage);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor al registrar la venta.");

            return response?.IdVenta ?? 0;
        }

        public async Task EliminarAsync(EliminarVentaSolicitudDTO solicitud)
        {
            var httpResponse = await _http.PutAsJsonAsync("/venta/eliminar", solicitud);
            var response = await httpResponse.Content.ReadFromJsonAsync<EliminarVentaEnvoltorio>();

            if (response?.ErroresValidacion?.Any() == true)
                throw new Exception(response.ErroresValidacion.First().ErrorMessage);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor al anular la venta.");
        }
        public async Task EditarAsync(EditarVentaSolicitudDTO solicitud)
        {
            var httpResponse = await _http.PutAsJsonAsync("/venta/editar", solicitud);
            var response = await httpResponse.Content.ReadFromJsonAsync<EditarVentaEnvoltorio>();

            if (response?.ErroresValidacion?.Any() == true)
                throw new Exception(response.ErroresValidacion.First().ErrorMessage);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor al editar la venta.");
        }

        private static VentaRespuestaViewModel MapearVenta(VentaRespuestaDTO dto)
        {
            return new VentaRespuestaViewModel
            {
                IdVenta = dto.IdVenta,
                Fecha = dto.Fecha,
                FechaRegistro = dto.FechaRegistro,
                IdCliente = dto.IdCliente,
                NombreCliente = dto.NombreCliente,
                IdUsuario = dto.IdUsuario,
                NombreVendedor = dto.NombreVendedor,
                Estado = dto.Estado,
                EstadoNombre = dto.EstadoNombre,
                MotivoAnulacion = dto.MotivoAnulacion,
                Total = dto.Total,
                MetodoPago = dto.MetodoPago,
                MetodoPagoNombre = dto.MetodoPagoNombre,
                TipoEntrega = dto.TipoEntrega,
                TipoEntregaNombre = dto.TipoEntregaNombre,
                IdVentaCorregida = dto.IdVentaCorregida,
                Detalles = dto.Detalles.Select(d => new DetalleVentaRespuestaViewModel
                {
                    IdDetalleVenta = d.IdDetalleVenta,
                    IdUnidadVenta = d.IdUnidadVenta,
                    NombreProducto = d.NombreProducto,
                    Unidad = d.Unidad,
                    Cantidad = d.Cantidad,
                    Precio = d.Precio,
                    Subtotal = d.Subtotal
                }).ToList()
            };
        }
    }
}
