using Practica.Blazor.ViewModels.PedidoViewModels;
using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.Envoltorios.PedidoEnvoltorio;
using System.Net.Http.Json;

namespace Practica.Blazor.Services.PedidoService
{
    public class PedidoService : IPedidoService
    {
        private readonly HttpClient _http;

        public PedidoService(HttpClient http)
        {
            _http = http;
        }
        // Crear pedido
        public async Task CrearAsync(CrearPedidoSolicitudDTO pedido)
        {//le envía un post a la api con el pedido ya convertido a json
            var httpResponse = await _http.PostAsJsonAsync("/crear/pedido", pedido);
            var response = await httpResponse.Content.ReadFromJsonAsync<CrearPedidoEnvoltorio>();
            //lee la respuesta de la api y la convierte a un objeto CrearPedidoEnvoltorio
            if (response?.ErroresValidacion?.Any() == true)
                throw new Exception(response.ErroresValidacion.First().ErrorMessage);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor al crear el pedido.");
        }

        // Obtener todos los pedidos
        public async Task<List<PedidoRespuestaViewModel>> ObtenerTodosAsync()
        {
            var response = await _http.GetFromJsonAsync<ObtenerTodosPedidoEnvoltorio>("/pedidos");
            //envía un GET a la URL "pedidos" y espera recibir una respuesta JSON
            if (response != null && response.Errores.Any())//verifica si hay errores en la respuesta
                throw new Exception($"Error de la API: {response.Errores.First().ErrorMessage}");
            // si la api no devolvio nada retorna una lista vacia
            if (response?.Pedidos == null)
                return new List<PedidoRespuestaViewModel>();
            // mapea dto a viewmodel
            return response.Pedidos.Select(dto => new PedidoRespuestaViewModel
            {
                IdPedido = dto.IdPedido,
                IdCliente = dto.IdCliente,
                NombreCliente = dto.NombreCliente,
                ApellidoCliente = dto.ApellidoCliente,
                FechaPedido = dto.FechaPedido,
                Estado = dto.Estado,
                FechaEntrega = dto.FechaEntrega
            }).ToList();// convierte la lista de DTOs a una lista de ViewModels
        }

        // Obtener pedido por Id
        public async Task<PedidoRespuestaViewModel> ObtenerPorIdAsync(int idPedido)
        {
            var response = await _http.GetFromJsonAsync<ObtenerPedidoPorIdEnvoltorio>($"/pedido/{idPedido}");

            if (response?.ErroresValidacion?.Any() == true)
                throw new Exception(response.ErroresValidacion.First().ErrorMessage);

            if (response?.Pedido == null)
                throw new Exception("Pedido no encontrado");

            var dto = response.Pedido;
            return new PedidoRespuestaViewModel
            {
                IdPedido = dto.IdPedido,
                IdCliente = dto.IdCliente,
                NombreCliente = dto.NombreCliente,
                ApellidoCliente = dto.ApellidoCliente,
                FechaPedido = dto.FechaPedido,
                Estado = dto.Estado
            };
        }

        public async Task<DetallePedidoViewModel> ObtenerDetalleCompletoAsync(int idPedido)
        {
            var response = await _http.GetFromJsonAsync<ObtenerDetalleEnvoltorio>($"pedido/{idPedido}/detalle");

            if (response == null)
                throw new Exception("Pedido no encontrado");

            return new DetallePedidoViewModel
            {
                IdPedido = response.Pedido.IdPedido,
                IdCliente = response.Pedido.IdCliente,
                NombreCliente = response.Pedido.NombreCliente,
                Direccion = response.Pedido.Direccion,
                Telefono = response.Pedido.Telefono,
                Estado = response.Pedido.Estado,
                FechaPedido = response.Pedido.FechaPedido,
                TipoEntrega = response.Pedido.TipoEntrega,
                FechaEntrega = response.Pedido.FechaEntrega,
                FechaCambioEstado = response.Pedido.FechaCambioEstado,
                Detalles = response.Detalles

                    .Select(d => new DetalleProductoViewModel
                    {
                        IdProducto = d.IdProducto,
                        Tipo = d.Tipo,
                        Cantidad = d.Cantidad,
                        IdUnidadVenta = d.IdUnidadVenta,
                        NombreUnidad = d.NombreUnidad,
                        Precio = d.Precio
                    }).ToList()
            };
        }
        // Actualizar pedido
        public async Task ActualizarAsync(int id, ActualizarPedidoSolicitud pedido)
        {
            var response = await _http.PutAsJsonAsync("pedido/actualizar", pedido);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadFromJsonAsync<ActualizarPedidoEnvoltorio>();
                throw new Exception(error?.Mensaje ?? "Error al actualizar el pedido");
            }
        }


        // Eliminar pedido
        public async Task EliminarAsync(int id)
        {
            var httpResponse = await _http.PutAsync($"/pedido/borrar/{id}", null);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception($"Error al eliminar el pedido {id}");
        }
    }
}
