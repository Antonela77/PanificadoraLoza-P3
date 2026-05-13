using Practica.Blazor.ViewModels.ClienteViewModels;
using Practica.Blazor.ViewModels.TipoProductoViewModels;
using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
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
        // Crear tipo de producto
        public async Task CrearAsync(CrearTipoProductoSolicitudDTO tipoProducto)
        {   //le envía un post a la api con el tipo de producto
            var httpResponse = await _http.PostAsJsonAsync("/crear/tipoproducto", tipoProducto);//envía una solicitud POST a la URL "tipo-producto" con el objeto tipoProducto serializado como JSON
            var response = await httpResponse.Content.ReadFromJsonAsync<CrearTipoProductoEnvoltorio>();
            //lee la respuesta de la api y la convierte a un objeto CrearTipoProductoEnvoltorio

            // si vino un error de validación
            if (response?.ErroresValidacion?.Any() == true)
                throw new Exception(response.ErroresValidacion.First().ErrorMessage);

            // si el server devolvió error y no hubo envoltorio válido
            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor.");



            // Si no hubo errores, la ejecución continúa y el Task termina.¿
        }



        // Obtener todos los tipos de producto
        public async Task<List<TipoProductoRespuestaViewModel>> ObtenerTodosAsync()//declaro un método asincrono llamado ObtenerTodosAsync que
                                                                              //devuelve una lista de objetos TipoProductoRespuestaViewModel
        {
            var response = await _http.GetFromJsonAsync<ObtenerTodosTipoProductoEnvoltorio>("/tiposproductos");//envía una solicitud GET a la URL "tipos-producto" y espera recibir una respuesta JSON que se deserializa en un objeto ObtenerTodosTiposProductoEnvoltorio
            // llama al _http y hace un get a la ruta tipos-producto,convierte el json en un objeto ObtenerTodosTiposProductoEnvoltorio
            //await espera la respuesta asincronamente y la asigna a la variable response

            if (response != null && response.Errores.Any())
            {

                throw new Exception($"Error de la API: {response.Errores.First().ErrorMessage}");
            }
            if (response?.TiposProductos == null) //verifica si la propiedad TiposProducto del objeto response es nula
            {
                return new List<TipoProductoRespuestaViewModel>(); //si la api no devolvio nada retorna una lista vacia
            }

            return response?.TiposProductos.Select(dto => new TipoProductoRespuestaViewModel // mapea dto a viewmodel
            {
                IdTipoProducto = dto.IdTipoProducto,
                TipoProducto = dto.TipoProd,
                Descripcion = dto.Descripcion


            }).ToList();
        }

        //ObtenerPorId

        public async Task<TipoProductoRespuestaViewModel> ObtenerPorIdAsync(int idTipoProducto)
        {
            var response = await _http.GetFromJsonAsync<ObtenerTipoProductoPorIdEnvoltorio>($"tipoproducto/{idTipoProducto}");
            if (response != null && response.ErroresValidacion.Any())//verifica si la respuesta contiene errores de validación

            {
                throw new Exception($"Error de la API: {response.ErroresValidacion.First().ErrorMessage}");
            }
            if (response?.TipoProducto == null)
            {
                throw new Exception("Tipo de producto no encontrado"); // si no se encuentra el tipo, lanza una excepción
            }
            var dto = response.TipoProducto; //mapea dto a viewmodel
            return new TipoProductoRespuestaViewModel //devuelve un objeto ViewModel con los datos del tipo de producto ya mapeados
            {
                IdTipoProducto = dto.IdTipoProducto,//asigna las propiedades del DTO a las propiedades del ViewModel
                TipoProducto = dto.TipoProd,
                Descripcion = dto.Descripcion
            };
        }
        //  Actualizar tipo de producto
        public async Task ActualizarAsync(int id, ActualizarTipoProductoSolicitud tipoProducto)
        {
        //    var response = await _http.PutAsJsonAsync("/tipoproducto/actualizar", tipoProducto);

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        var error = await response.Content.ReadFromJsonAsync<ActualizarTipoProductoEnvoltorio>();
        //        throw new Exception(error?.Mensaje ?? "Error al actualizar el tipo de producto");
        //    }
            var httpResponse = await _http.PutAsJsonAsync("/tipoproducto/actualizar", tipoProducto);

            var response = await httpResponse.Content
                .ReadFromJsonAsync<ActualizarTipoProductoEnvoltorio>();

            // si el caso de uso devolvió errores de negocio
            if (response?.Errores?.Any() == true)
                throw new Exception(response.Errores.First().ErrorMessage);

            // 🔹 error técnico
            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception("Error del servidor al actualizar el tipo de producto.");


        }




        // Eliminar tipo de producto
        public async Task EliminarAsync(int id)
        {
            var httpResponse = await _http.PutAsync($"tipoproducto/borrar/{id}", null);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new Exception($"Error al eliminar el el tipo de producto {id}");
            }
        }
    }
}
