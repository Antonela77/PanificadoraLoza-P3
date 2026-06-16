using PracticaInversionDeDependencias;
using PracticaProgramacion.WebApi.EndPoints;



var builder = WebApplication.CreateBuilder(args); //crea el constructor de la aplicación web
var connectionStringName = "DefaultConnection"; // cambiar si uso otro nombre en appsettings.json

// REGISTRO DE DEPENDENCIAS
builder.Services.AddPracticaServices(builder.Configuration, connectionStringName);

// INFRA DE ASP.NET CORE
//builder.Services.AddPracticaServices(builder.Configuration, connectionStringName);
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor",
        policy =>
        {
            policy.WithOrigins("https://localhost:7273") // Blazor
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});
var app = builder.Build();

app.UseCors("AllowBlazor"); //conf cors

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Registrar los endpoints de la aplicación 

app.CrearClienteEndPoint();
app.ObtenerTodosClientesEndPoint();
app.ObtenerClientePorIdEndPoint();
app.EliminarClienteEndPoint();
app.ActualizarClienteEndPoint();
app.RestaurarClienteEndPoint();

app.CrearTipoProductoEndPoint();
app.ObtenerTodosTiposProductoEndPoint();
app.ObtenerTipoProductoPorIdEndPoint();
app.ActualizarTipoProductoEndPoint();
app.EliminarTipoProductoEndPoint();

app.CrearPedidoEndPoint();
app.ObtenerTodosPedidosEndPoint();
app.ObtenerPedidoPorIdEndPoint();
app.EliminarPedidoEndPoint();
app.ActualizarPedidoEndPoint();
app.ObtenerDetallePedidoEndPoint();

app.CrearUnidadVentaEndPoint();
app.ObtenerUnidadesVentaEndPoint();
app.ActualizarUnidadVentaEndPoint();
app.EliminarUnidadVentaEndPoint();

// Recetas
app.CrearRecetaEndPoint();
app.ObtenerTodasRecetasEndPoint();
app.ObtenerRecetaPorIdEndPoint();
app.ActualizarRecetaEndPoint();
app.EliminarRecetaEndPoint();

// Ingredientes
app.CrearIngredienteEndPoint();
app.ActualizarIngredienteEndPoint();
app.EliminarIngredienteEndPoint();


app.Run();
