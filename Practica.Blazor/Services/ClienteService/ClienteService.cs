using Practica.Blazor.ViewModels.ClienteViewModels;
using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using System.Net.Http;
using System.Net.Http.Json;

namespace Practica.Blazor.Services.ClienteService
{
    public class ClienteService : IClienteService
    {
        private readonly HttpClient _http;  

        public ClienteService(HttpClient http) // Constructor que recibe HttpClient
        {
            _http = http; // Asigna el HttpClient al campo privado _http
        }
        // Crear cliente
        public async Task<int?> CrearAsync(CrearClienteSolicitudDTO cliente)
        {
            var httpResponse = await _http.PostAsJsonAsync("/crear/cliente", cliente);

            // leer como string primero para evitar excepciones en status 4xx
            var json = await httpResponse.Content.ReadAsStringAsync();



            // deserializar manualmente
            var response = System.Text.Json.JsonSerializer.Deserialize<CrearClienteEnvoltorio>(
                json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            // 409 = cliente eliminado
            if (httpResponse.StatusCode == System.Net.HttpStatusCode.Conflict)
                return response?.ClienteEliminadoId;

            // errores de validación
            if (response?.ErroresValidacion?.Any() == true)
                throw new Exception(response.ErroresValidacion.First().ErrorMessage);

            // error genérico
            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor.");

            return null;
        }
        public async Task RestaurarAsync(int idCliente)
        {
            var httpResponse = await _http.PutAsync($"cliente/restaurar/{idCliente}", null);

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error al restaurar el cliente.");
        }


        // Obtener todos los clientes
        public async Task<List<ClienteRespuestaViewModel>> ObtenerTodosAsync()// método ObtenerTodosAsync que devuelve una lista de objetos ClienteRespuestaViewModel
        {
            var response = await _http.GetFromJsonAsync<ObtenerTodosClientesEnvoltorio>("clientes");
            //envía un GET a la URL "clientes" y espera recibir una respuesta JSON 
            // convierte el json en un objeto ObtenerTodosClientesEnvoltorio
            //await espera la respuesta asincronamente y la asigna a la variable response

            if (response != null && response.Errores.Any())
            {

                throw new Exception($"Error de la API: {response.Errores.First().ErrorMessage}");
            }
            if (response?.Clientes == null) //verifica si la propiedad Clientes del objeto response es nula
            {
                return new List<ClienteRespuestaViewModel>(); //si la api no devolvio nada retorna una lista vacia
            }

            return response?.Clientes.Select(dto => new ClienteRespuestaViewModel // mapea dto a viewmodel
            {
                IdCliente = dto.IdCliente,
                NombreCliente = dto.NombreCliente,
                ApellidoCliente= dto.ApellidoCliente,
                Dni = dto.Dni,
                Direccion = dto.Direccion,
                Telefono = dto.Telefono,
                Correo = dto.Correo

            }).ToList(); 
        }

        //ObtenerPorId

        public async Task<ClienteRespuestaViewModel> ObtenerPorIdAsync(int idCliente)
        {
            var response = await _http.GetFromJsonAsync<ObtenerClientePorIdEnvoltorio>($"cliente/{idCliente}");
            if (response != null && response.ErroresValidacion.Any())//verifica si la respuesta contiene errores de validación
                                                                     
            {
                throw new Exception($"Error de la API: {response.ErroresValidacion.First().ErrorMessage}");
            }
            if (response?.Cliente == null)
            {
                throw new Exception("Cliente no encontrado"); // si no se encuentra el cliente, lanza una excepción
            }
            var dto = response.Cliente; //mapea dto a viewmodel
            return new ClienteRespuestaViewModel //devuelve un objeto ViewModel con los datos del cliente ya mapeados
            {
                IdCliente = dto.IdCliente,//asigna las propiedades del DTO a las propiedades del ViewModel
                NombreCliente = dto.NombreCliente,
                ApellidoCliente= dto.ApellidoCliente,
                Dni = dto.Dni,
                Direccion = dto.Direccion,
                Telefono = dto.Telefono,
                Correo = dto.Correo
            };
        }
        //  Actualizar cliente
        public async Task ActualizarAsync(int id, ActualizarClienteSolicitud cliente)
        {
            var response = await _http.PutAsJsonAsync("cliente/actualizar", cliente);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadFromJsonAsync<ActualizarClienteEnvoltorio>();
                throw new Exception(error?.Mensaje ?? "Error al actualizar cliente");
            }
            
            
        }




        // Eliminar cliente
        public async Task EliminarAsync(int id)
        {
            var httpResponse = await _http.PutAsync($"cliente/borrar/{id}", null);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new Exception($"Error al eliminar el cliente {id}");
            }
        }
    }
} 