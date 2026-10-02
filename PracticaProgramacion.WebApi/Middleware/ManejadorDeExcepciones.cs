using Microsoft.AspNetCore.Diagnostics;
using PracticaRepositorio.Excepciones;
using System.Net;
using System.Text.Json;

namespace PracticaProgramacion.WebApi.Middleware
{
    public static class ManejadorDeExcepciones
    {
        public static void UseManejadorDeExcepciones(this WebApplication app)
        {
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    var feature = context.Features.Get<IExceptionHandlerFeature>();
                    var excepcion = feature?.Error;

                    int statusCode;
                    string mensaje;

                    switch (excepcion)
                    {
                        case DBMySqlException dbEx:
                            statusCode = dbEx.Number;
                            mensaje = dbEx.MessageError;
                            break;

                        case MySqlConnector.MySqlException mysqlEx when mysqlEx.Number == 1042:
                            statusCode = 503;
                            mensaje = "El servidor de base de datos no está disponible.";
                            break;

                        case MySqlConnector.MySqlException mysqlEx when mysqlEx.Number == 1045:
                            statusCode = 401;
                            mensaje = "Usuario o contraseña de base de datos inválido.";
                            break;

                        case MySqlConnector.MySqlException:
                            statusCode = 500;
                            mensaje = "Error de base de datos inesperado.";
                            break;

                        case TimeoutException:
                            statusCode = 504;
                            mensaje = "La base de datos tardó demasiado en responder.";
                            break;

                        default:
                            statusCode = 500;
                            mensaje = "Ocurrió un error inesperado en el servidor.";
                            break;
                    }

                    context.Response.StatusCode = statusCode;
                    context.Response.ContentType = "application/json";

                    var respuesta = new
                    {
                        Error = mensaje,
                        StatusCode = statusCode
                    };

                    await context.Response.WriteAsync(JsonSerializer.Serialize(respuesta));
                });
            });
        }
    }
}