using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Practica.Blazor;
using Practica.Blazor.Auth;
using Practica.Blazor.Services.ClienteService;
using Practica.Blazor.Services.IngredienteService;
using Practica.Blazor.Services.PedidoService;
using Practica.Blazor.Services.ReporteService;
using Practica.Blazor.Services.TipoProductoService;
using Practica.Blazor.Services.UnidadVentaService;
using Practica.Blazor.Services.UsuarioService;
using Practica.Blazor.Services.RecetaService;
using Practica.Blazor.Services.VentaService;


var builder = WebAssemblyHostBuilder.CreateDefault(args); //crea el host para la aplicación Blazor WebAssembly
builder.RootComponents.Add<App>("#app"); //muestra el componente principal App en el elemento con id "app" en el HTML
builder.RootComponents.Add<HeadOutlet>("head::after"); //permite agregar contenido al head del documento HTML

builder.Services.AddHttpClient<ITipoProductoService, TipoProductoService>(tipo => //registra el servicio TipoProductoService para la interfaz ITipoProductoService usando HttpClient
{
    // Uso la dirección de mi API
    tipo.BaseAddress = new Uri("https://localhost:7287");
});
builder.Services.AddHttpClient<IClienteService, ClienteService>(client => //registra el servicio ClienteService para la interfaz IClienteService usando HttpClient
//inyectando un HttpClient configurado
{
    // Uso la dirección de mi API
    client.BaseAddress = new Uri("https://localhost:7287");
});

builder.Services.AddHttpClient<IPedidoService, PedidoService>(client => //registra el servicio PedidoService para la interfaz IPedidoService usando HttpClient
//inyectando un HttpClient configurado
//cada vez que se inyecta IPedidoService, se crea un PedidoService con este HttpClient
{
    // Uso la dirección de mi API
    client.BaseAddress = new Uri("https://localhost:7287");
});

// Servicios de autenticación y autorización
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<SesionUsuario>();
builder.Services.AddScoped<AuthenticationStateProvider, ProveedorAutenticacion>();
builder.Services.AddScoped<ProveedorAutenticacion>();

// Registra el servicio de usuario
builder.Services.AddHttpClient<IUsuarioService, UsuarioService>(client =>
{   client.BaseAddress = new Uri("https://localhost:7287");
}); 
//Registra el servicio de unidad de venta
builder.Services.AddHttpClient<IUnidadVentaService, UnidadVentaService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7287");
});

// Registra el servicio de reporte
builder.Services.AddHttpClient<IReporteService, ReporteService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7287");
});

// Registra el servicio de receta
builder.Services.AddHttpClient<IRecetaService, RecetaService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7287");
});
builder.Services.AddHttpClient<IIngredienteService, IngredienteService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7287");
});
builder.Services.AddHttpClient<IVentaService, VentaService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7287");
});

await builder.Build().RunAsync(); //construye y ejecuta la aplicación
