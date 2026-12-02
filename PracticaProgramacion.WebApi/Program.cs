using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PracticaInversionDeDependencias;
using PracticaProgramacion.WebApi.EndPoints;
using PracticaProgramacion.WebApi.Middleware;
using System.Text;



var builder = WebApplication.CreateBuilder(args); //crea el constructor de la aplicaci�n web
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

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])
            )
        };
    });
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

app.UseCors("AllowBlazor"); //conf cors

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseManejadorDeExcepciones(); //para manejar las excepciones

// Registrar los endpoints de la aplicaci�n 

app.CrearClienteEndPoint();
app.ObtenerTodosClientesEndPoint();
app.ObtenerClientePorIdEndPoint();
app.EliminarClienteEndPoint();
app.ActualizarClienteEndPoint();
app.RestaurarClienteEndPoint();
app.ObtenerClientesEliminadosEndPoint();

app.CrearTipoProductoEndPoint();
app.ObtenerTodosTiposProductoEndPoint();
app.ObtenerTipoProductoPorIdEndPoint();
app.ActualizarTipoProductoEndPoint();
app.EliminarTipoProductoEndPoint();
app.GuardarProductoEndPoint();

app.CrearPedidoEndPoint();
app.ObtenerTodosPedidosEndPoint();
app.ObtenerPedidoPorIdEndPoint();
app.EliminarPedidoEndPoint();
app.ActualizarPedidoEndPoint();
app.ObtenerDetallePedidoEndPoint();

app.CrearUsuarioEndPoint();
app.ActualizarUsuarioEndPoint();
app.ObtenerTodosUsuariosEndPoint();
app.EliminarUsuarioEndPoint();
app.ObtenerUsuarioPorIdEndPoint();
app.LoginEndPoint();

app.CrearUnidadVentaEndPoint();
app.ObtenerUnidadesVentaEndPoint();
app.ActualizarUnidadVentaEndPoint();
app.EliminarUnidadVentaEndPoint();

app.ObtenerReporteEndPoint();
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

// Ventas
app.ObtenerTodasVentasEndPoint();
app.ObtenerVentaPorIdEndPoint();
app.CrearVentaEndPoint();
app.EliminarVentaEndPoint();
app.EditarVentaEndPoint();

app.Run();
