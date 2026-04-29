using Microsoft.AspNetCore.Components.Forms;
using Practica.Blazor.ViewModels.ClienteViewModels;
using Practica.Blazor.ViewModels.PedidoViewModels;
using Practica.Blazor.ViewModels.TipoProductoViewModels;
using PracticaReglasDeNegocio.DTOs.PedidoDTOs;

namespace Practica.Blazor.Pages.Pedido
{
    public partial class CrearPedido
    {
        // el viewmodel que va a usar el formulario
        private CrearPedidoViewModel pedidoModelo = new();
        private string? errorMessage; //para errores que vienen de la api
        private string? successMessage;
        private DetallePedido detallePedido = new();
        private EditContext? detalleEditContext;
        private bool mostrarErrorDetalle = false;

        // fecha mínima seleccionable en el date picker = hoy + 48hs
        // se usa como atributo "min" del input type="date" para restricción visual
        // la validación real de las 48hs vive en CrearPedidoCasoDeUso
        private string fechaMinima = DateTime.Now.AddHours(48).ToString("yyyy-MM-dd");

        // listas que se llenan con los clientes y tipos de productos
        private List<ClienteRespuestaViewModel> clientes = new();
        private List<TipoProductoRespuestaViewModel> tipos = new();

        // Método que se ejecuta cuando la página se inicializa
        protected override async Task OnInitializedAsync()
        {
            // Traer todos los clientes desde el backend
            clientes = await clienteService.ObtenerTodosAsync();

            // Traer todos los tipos de producto desde el backend
            tipos = await tipoService.ObtenerTodosAsync();

            // Inicializar EditContext para el detalle
            detalleEditContext = new EditContext(detallePedido);
        }

        private void AgregarDetalle()
        {
            mostrarErrorDetalle = false;
            errorMessage = null;
            if (detallePedido.IdTipoProducto <= 0)
            {
                mostrarErrorDetalle = true;
                return;
            }
            if (detallePedido.Cantidad < 1 || detallePedido.Cantidad > 10000)
            {
                errorMessage = "La cantidad debe estar entre 1 y 10000";
                return;
            }

            pedidoModelo.DetallesPedido.Add(new DetallePedido
            {
                IdTipoProducto = detallePedido.IdTipoProducto,
                Cantidad = detallePedido.Cantidad
            });

            detallePedido = new DetallePedido();
        }

        private void EliminarDetalle(DetallePedido detalle)
        {
            pedidoModelo.DetallesPedido.Remove(detalle);
        }

        // Método que se ejecuta al hacer click en Cancelar
        private void Cancelar()
        {
            NavManager.NavigateTo("/pedido");
        }

        // Método que se ejecuta al enviar el formulario
        private async Task HandleValidSubmit()
        {
            if (pedidoModelo.DetallesPedido.Count == 0)
            {
                errorMessage = "Debe agregar al menos un producto al pedido.";
                return;
            }

            try
            {
                // Mapear ViewModel → DTO que espera el servicio
                // ahora incluimos FechaEntrega que viene del formulario
                var dtoCrear = new CrearPedidoSolicitudDTO
                (
                    pedidoModelo.IdCliente,
                    pedidoModelo.FechaPedido,   // fecha en que se registra el pedido = ahora
                    pedidoModelo.FechaEntrega,  // fecha de entrega elegida por el usuario
                    pedidoModelo.DetallesPedido.Select(d => new DetallePedidoDTO
                    {
                        IdProducto = d.IdTipoProducto,
                        Cantidad = d.Cantidad
                    }).ToList()
                );

                await pedidoService.CrearAsync(dtoCrear);

                successMessage = "Pedido creado exitosamente. Redirigiendo...";
                await Task.Delay(1000); //espera un segundo para que el usuario vea el mensaje
                NavManager.NavigateTo("/pedido");
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }
    }
}