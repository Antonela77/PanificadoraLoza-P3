using PracticaInversionDeDependencias;
using practicaprogramacion.EndPoints;



var builder = WebApplication.CreateBuilder(args);
var connectionStringName = "DefaultConnection"; // <-- Puedes cambiarlo si usas otro nombre en appsettings.json

// REGISTRO DE DEPENDENCIAS
builder.Services.AddPracticaServices(builder.Configuration, connectionStringName);

// INFRA DE ASP.NET CORE
//builder.Services.AddPracticaServices(builder.Configuration, connectionStringName);
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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

app.Run();
