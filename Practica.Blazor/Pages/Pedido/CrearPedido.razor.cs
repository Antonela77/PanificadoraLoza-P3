using Microsoft.AspNetCore.Components;
using Practica.Blazor.Services.UnidadVentaService;
using Practica.Blazor.ViewModels.ClienteViewModels;
using Practica.Blazor.ViewModels.PedidoViewModels;
using Practica.Blazor.ViewModels.TipoProductoViewModels;
using Practica.Blazor.ViewModels.UnidadVentaViewModels;
using PracticaReglasDeNegocio.DTOs.PedidoDTOs;

namespace Practica.Blazor.Pages.Pedido
{
    public partial class CrearPedido
    {
        // el viewmodel que va a usar el formulario
        private CrearPedidoViewModel pedidoModelo = new();

        private string? errorMessage;
        private string? successMessage;

        private DetallePedido detallePedido = new();

        private bool mostrarErrorDetalle = false;
        private bool mostrarErrorUnidad = false;

        private string fechaMinima = DateTime.Now.AddHours(48).Date.ToString("yyyy-MM-dd");

        // listas que se llenan con los clientes y tipos de productos
        private List<ClienteRespuestaViewModel> clientes = new();
        private List<TipoProductoRespuestaViewModel> tipos = new();

        private List<UnidadVentaRespuestaViewModel> unidadesDisponibles = new();
        private bool cargandoUnidades = false;

        [Inject]
        private IUnidadVentaService unidadVentaService { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            clientes = await clienteService.ObtenerTodosAsync();
            tipos = await tipoService.ObtenerTodosAsync();
        }

        private async Task OnProductoChange(ChangeEventArgs e)
        {
            mostrarErrorDetalle = false;
            mostrarErrorUnidad = false;

            unidadesDisponibles = new();

            detallePedido.IdUnidadVenta = 0;
            detallePedido.PrecioUnitario = 0;
            detallePedido.NombreUnidad = string.Empty;

            if (int.TryParse(e.Value?.ToString(), out int idTipo) && idTipo > 0)
            {
                detallePedido.IdTipoProducto = idTipo;

                cargandoUnidades = true;

                try
                {
                    unidadesDisponibles =
                        await unidadVentaService.ObtenerPorTipoProductoAsync(idTipo);
                }
                catch
                {
                    unidadesDisponibles = new();
                }
                finally
                {
                    cargandoUnidades = false;
                }
            }
            else
            {
                detallePedido.IdTipoProducto = 0;
            }
        }

        private void OnUnidadChange(ChangeEventArgs e)
        {
            mostrarErrorUnidad = false;

            if (int.TryParse(e.Value?.ToString(), out int idUnidad) && idUnidad > 0)
            {
                detallePedido.IdUnidadVenta = idUnidad;

                var unidad = unidadesDisponibles
                    .FirstOrDefault(u => u.IdUnidadVenta == idUnidad);

                if (unidad != null)
                {
                    detallePedido.PrecioUnitario = unidad.Precio;
                    detallePedido.NombreUnidad = unidad.Descripcion;
                }
            }
            else
            {
                detallePedido.IdUnidadVenta = 0;
                detallePedido.PrecioUnitario = 0;
                detallePedido.NombreUnidad = string.Empty;
            }
        }

        private void AgregarDetalle()
        {
            mostrarErrorDetalle = false;
            mostrarErrorUnidad = false;
            errorMessage = null;

            if (detallePedido.IdTipoProducto <= 0)
            {
                mostrarErrorDetalle = true;
                return;
            }

            if (detallePedido.IdUnidadVenta <= 0)
            {
                mostrarErrorUnidad = true;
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

                NombreTipoProducto = tipos
                    .FirstOrDefault(t =>
                        t.IdTipoProducto == detallePedido.IdTipoProducto)
                    ?.TipoProducto ?? "",

                IdUnidadVenta = detallePedido.IdUnidadVenta,
                NombreUnidad = detallePedido.NombreUnidad,
                PrecioUnitario = detallePedido.PrecioUnitario,
                Cantidad = detallePedido.Cantidad
            });

            detallePedido = new DetallePedido();
            unidadesDisponibles = new();
        }

        private void EliminarDetalle(DetallePedido detalle)
        {
            pedidoModelo.DetallesPedido.Remove(detalle);
        }

        // Método que se ejecuta al enviar el formulario
        private void Cancelar()
        {
            NavManager.NavigateTo("/pedido");
        }

        private async Task ManejarEnvioValido()
        {
            if (pedidoModelo.DetallesPedido.Count == 0)
            {
                errorMessage = "Debe agregar al menos un producto al pedido.";
                return;
            }
            // Compara solo la fecha, ignorando la hora
            var fechaMinima = DateTime.Now.AddHours(48).Date;
            if (pedidoModelo.FechaEntrega.Date < fechaMinima)
            {
                errorMessage = $"La fecha de entrega debe ser al menos {fechaMinima:dd/MM/yyyy}.";
                return;
            }

            try
            {
                // Mapear ViewModel al DTO que espera el servicio
                var dtoCrear = new CrearPedidoSolicitudDTO(
                    pedidoModelo.IdCliente,
                    pedidoModelo.FechaPedido,
                    pedidoModelo.FechaEntrega,
                    pedidoModelo.DetallesPedido.Select(d => new DetallePedidoDTO
                    {
                        IdProducto = d.IdTipoProducto,
                        Cantidad = d.Cantidad,
                        IdUnidadVenta = d.IdUnidadVenta,
                        Precio = d.PrecioUnitario
                    }).ToList()
                );

                await pedidoService.CrearAsync(dtoCrear);

                successMessage =
                    "Pedido creado exitosamente. Redirigiendo...";

                await Task.Delay(1000);

                NavManager.NavigateTo("/pedido");
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }
    }
}