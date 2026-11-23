using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Practica.Blazor.Services.UnidadVentaService;
using Practica.Blazor.ViewModels.ClienteViewModels;
using Practica.Blazor.ViewModels.PedidoViewModels;
using Practica.Blazor.ViewModels.TipoProductoViewModels;
using Practica.Blazor.ViewModels.UnidadVentaViewModels;
using Practica.Entidades.Enums;
using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using Practica.Entidades.Enums;

namespace Practica.Blazor.Pages.Pedido
{
    public partial class CrearPedido
    {
        // el viewmodel que va a usar el formulario
        private CrearPedidoViewModel pedidoModelo = new();

        private string? errorMessage;
        // cartel de "pedido cargado"
        private bool mostrarToast = false;
        private string mensajeToast = "";

        // confirmación al cancelar o salir del formulario
        private bool mostrarConfirmacion = false;
        private bool permitirSalir = false;
        private string urlDestino = "/pedido";

        // hay algo cargado que se perdería al salir
        private bool HayCambios => !permitirSalir
            && (pedidoModelo.IdCliente > 0 || pedidoModelo.DetallesPedido.Any());



        private string fechaMinima = DateTime.Now.AddHours(48).Date.ToString("yyyy-MM-dd");

        // listas que se llenan con los clientes y tipos de productos
        private List<ClienteRespuestaViewModel> clientes = new();
        private List<TipoProductoRespuestaViewModel> tipos = new();


        // unidades de venta ya consultadas por producto (para no repetir la consulta)
        private Dictionary<int, List<UnidadVentaRespuestaViewModel>> unidadesPorProducto = new();

        // cambia en cada alta para que el buscador de producto quede vacío
        private int selectorKey = 0;
        private bool agregandoProducto = false;

        [Inject]
        private IUnidadVentaService unidadVentaService { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            clientes = await clienteService.ObtenerTodosAsync();
            tipos = await tipoService.ObtenerTodosAsync();
        }


        // Al elegir un producto: se agrega al detalle con cantidad 1 y la primera unidad.
        // Si ya estaba con esa unidad, suma 1 a la cantidad.
        private async Task OnProductoElegido(int idTipoProducto)
        {
            if (idTipoProducto <= 0 || agregandoProducto)
                return;

            agregandoProducto = true;
            errorMessage = null;

            try
            {
                if (!unidadesPorProducto.TryGetValue(idTipoProducto, out var unidades))
                {
                    try
                    {
                        unidades = await unidadVentaService.ObtenerPorTipoProductoAsync(idTipoProducto);
                    }
                    catch
                    {
                        unidades = new();
                    }
                    unidadesPorProducto[idTipoProducto] = unidades;
                }

                if (unidades.Count == 0)
                {
                    errorMessage = "Ese producto no tiene unidades de venta cargadas.";
                    selectorKey++;
                    return;
                }

                var unidad = unidades[0];

                var existente = pedidoModelo.DetallesPedido.FirstOrDefault(d =>
                    d.IdTipoProducto == idTipoProducto && d.IdUnidadVenta == unidad.IdUnidadVenta);

                if (existente != null)
                {
                    existente.Cantidad++;
                }
                else
                {
                    pedidoModelo.DetallesPedido.Add(new DetallePedido
                    {
                        IdTipoProducto = idTipoProducto,
                        NombreTipoProducto = tipos.FirstOrDefault(t => t.IdTipoProducto == idTipoProducto)?.TipoProducto ?? "",
                        IdUnidadVenta = unidad.IdUnidadVenta,
                        NombreUnidad = NombreUnidadCorto(unidad.Descripcion),
                        PrecioUnitario = unidad.Precio,
                        Cantidad = 1
                    });
                }

                selectorKey++;
            }
            finally
            {
                agregandoProducto = false;
            }
        }

        // Nombre de la unidad sin el precio ("Media docena — $1.200" -> "Media docena"); el kilo se muestra como kg
        private static string NombreUnidadCorto(string? descripcion)
        {
            var nombre = (descripcion ?? "").Split('—')[0].Trim();
            return nombre.Equals("Kilo", StringComparison.OrdinalIgnoreCase) ? "kg" : nombre;
        }

        // La cantidad siempre es un entero entre 1 y 10000 (nunca 0 ni negativa)
        private void CambiarCantidad(DetallePedido detalle, ChangeEventArgs e)
        {
            if (!int.TryParse(e.Value?.ToString(), out var cantidad) || cantidad < 1)
                cantidad = 1;
            if (cantidad > 10000)
                cantidad = 10000;

            detalle.Cantidad = cantidad;
        }

        // Cambia la unidad de una fila del detalle y actualiza su precio
        private void CambiarUnidad(DetallePedido detalle, ChangeEventArgs e)
        {
            if (!int.TryParse(e.Value?.ToString(), out var idUnidad))
                return;

            if (!unidadesPorProducto.TryGetValue(detalle.IdTipoProducto, out var unidades))
                return;

            var unidad = unidades.FirstOrDefault(u => u.IdUnidadVenta == idUnidad);
            if (unidad == null)
                return;

            detalle.IdUnidadVenta = unidad.IdUnidadVenta;
            detalle.NombreUnidad = NombreUnidadCorto(unidad.Descripcion);
            detalle.PrecioUnitario = unidad.Precio;
        }

        private void EliminarDetalle(DetallePedido detalle)
        {
            pedidoModelo.DetallesPedido.Remove(detalle);
        }

        // botón Cancelar: pregunta solo si hay datos cargados
        private void PedirCancelar()
        {
            urlDestino = "/pedido";
            if (HayCambios)
                mostrarConfirmacion = true;
            else
                NavManager.NavigateTo("/pedido");
        }

        // se dispara al hacer clic en otro módulo del menú (o cualquier link interno)
        private async Task AlNavegar(LocationChangingContext contexto)
        {
            if (!HayCambios)
                return;

            contexto.PreventNavigation();
            urlDestino = contexto.TargetLocation;
            mostrarConfirmacion = true;
            await Task.CompletedTask;
        }

        private void SeguirEditando() => mostrarConfirmacion = false;

        private void ConfirmarSalida()
        {
            permitirSalir = true;
            mostrarConfirmacion = false;
            NavManager.NavigateTo(urlDestino);
        }

        private async Task MostrarToast(string mensaje)
        {
            mensajeToast = mensaje;
            mostrarToast = true;
            StateHasChanged();
            await Task.Delay(4000);
            mostrarToast = false;
            await InvokeAsync(StateHasChanged);
        }

        private async Task ManejarEnvioValido()
        {
            if (pedidoModelo.DetallesPedido.Count == 0)
            {
                errorMessage = "Debe agregar al menos un producto al pedido.";
                return;
            }
            if (pedidoModelo.DetallesPedido.Any(d => d.Cantidad < 1 || d.Cantidad > 10000))
            {
                errorMessage = "La cantidad de cada producto debe estar entre 1 y 10000";
                return;
            }
            // Compara solo la fecha, ignorando la hora
            var fechaMinima = DateTime.Now.AddHours(48).Date;
            if (pedidoModelo.FechaEntrega.Date < fechaMinima)
            {
                errorMessage = $"La fecha de entrega debe ser al menos {fechaMinima:dd/MM/yyyy}.";
                return;
            }
            // Un envío a domicilio necesita que el cliente tenga domicilio
            if (pedidoModelo.TipoEntrega == TipoEntrega.EnvioADomicilio)
            {
                var clienteElegido = clientes.FirstOrDefault(c => c.IdCliente == pedidoModelo.IdCliente);
                var domicilio = clienteElegido?.Direccion?.Trim();
                if (string.IsNullOrWhiteSpace(domicilio) || domicilio == "-")
                {
                    errorMessage = "El cliente no tiene domicilio cargado: no se puede hacer un envío a domicilio.";
                    return;
                }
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
                )
                {
                    TipoEntrega = pedidoModelo.TipoEntrega
                };

                await pedidoService.CrearAsync(dtoCrear);

                // se queda en el formulario: lo deja limpio para cargar otro pedido
                pedidoModelo = new CrearPedidoViewModel();
                errorMessage = null;

                _ = MostrarToast("Pedido cargado correctamente");
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        // Nombre y apellido; si el apellido es "SIN APELLIDO" o está vacío, solo el nombre
        private static string NombreCompleto(ClienteRespuestaViewModel c)
        {
            var apellido = c.ApellidoCliente?.Trim() ?? "";
            var nombre = c.NombreCliente?.Trim() ?? "";
            if (string.IsNullOrEmpty(apellido) || apellido.Equals("SIN APELLIDO", StringComparison.OrdinalIgnoreCase))
                return nombre;
            return $"{nombre} {apellido}";
        }

        // Reusa la lógica que ya existía para cargar las unidades; si hay una sola, la elige sola
    }
}