using Microsoft.AspNetCore.Mvc;
using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.Interfaces.Controladores;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;

namespace practicaprogramacion.EndPoints
{
    public static class ClienteEndPoints
    {
        // Crear cliente 
        public static WebApplication CrearClienteEndPoint(this WebApplication app)
        {
            app.MapPost("/crear/cliente", async (CrearClienteSolicitud request, ICrearClienteControlador controller) =>
            {
                var result = await controller.CrearCliente(request);

                if (!string.IsNullOrEmpty(result.Mensaje) || result.ErroresValidacion != null)
                {
                    return Results.BadRequest(result);
                }
                else
                {
                    return Results.Ok(result);
                }

            });

            return app;
        }

        // Obtener todos los clientes
        public static WebApplication ObtenerTodosClientesEndPoint(this WebApplication app)
        {
            app.MapGet("/clientes", async (IObtenerTodosClientesControlador controller) =>
            {
                var clientes = await controller.ObtenerTodosClientes();

                if (clientes == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
                else if (clientes.Errores != 0 && !string.IsNullOrEmpty(clientes.Mensaje))
                {
                    return Results.BadRequest(clientes);
                }
                else
                {
                    return Results.Ok(clientes);
                }
            });

            return app;
        }

        // Obtener cliente por ID
        public static WebApplication ObtenerClientePorIdEndPoint(this WebApplication app)
        {
            app.MapGet("/cliente/{id}", async (IObtenerClientePorIdControlador controller, int id) =>
            {
                var cliente = await controller.ObtenerClientePorId(id);

                if (cliente == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);

                }
                else if (cliente.Errores != 0 && !string.IsNullOrEmpty(cliente.Mensaje))
                {
                    return Results.BadRequest(cliente);

                }
                else
                {
                    return Results.Ok(cliente);
                }
            });

            return app;
        }



        // Borrar cliente
        public static WebApplication EliminarClienteEndPoint(this WebApplication app)
        {
            app.MapPut("/cliente/borrar/{id}", async (IEliminarClienteControlador controller, int id) =>
            {
                var cliente = await controller.EliminarCliente(id);
                if (cliente == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);

                }
                else if (cliente.Errores != 0 && !string.IsNullOrEmpty(cliente.Mensaje))
                {
                    return Results.BadRequest(cliente);
                }
                else
                {
                    return Results.Ok(cliente);
                }
            });
            return app;
        }
    }
}
