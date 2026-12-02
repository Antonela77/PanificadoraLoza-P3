using Microsoft.AspNetCore.Mvc;
using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.ClienteControladores;

namespace PracticaProgramacion.WebApi.EndPoints
{
        public static class ClienteEndPoints
        {
            // Crear cliente 
            public static WebApplication CrearClienteEndPoint(this WebApplication app) // se crea el endpoint para crear cliente que va a ser de tipo WebApplication y app es el parametro que recibe
        {
                app.MapPost("/crear/cliente", async (CrearClienteSolicitudDTO request, ICrearClienteControlador controller) =>
                
                {
                    var result = await controller.CrearCliente(request);

                    // 1. Prioridad: ¿El cliente ya existe y se puede restaurar?
                    if (result.PuedeRestaurar)
                    {
                        // Devolvemos 409 Conflict para que el frontend sepa que debe mostrar el modal/botón de restaurar
                        return Results.Conflict(result);
                    }

                    // 2. ¿Hubo errores de validación o mensajes de error?
                    if (!string.IsNullOrEmpty(result.Mensaje) || result.ErroresValidacion != null)
                    {
                        return Results.BadRequest(result);
                    }

                    // 3. Todo salió bien
                    return Results.Ok(result);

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
                    else if (clientes.Errores != null && !string.IsNullOrEmpty(clientes.Mensaje))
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
        // Obtener clientes eliminados
        public static WebApplication ObtenerClientesEliminadosEndPoint(this WebApplication app)
        {
            app.MapGet("/clientes/eliminados", async (IObtenerTodosClientesControlador controller) =>
            {
                var clientes = await controller.ObtenerTodosClientes(true);

                if (clientes == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
                else if (clientes.Errores != null && !string.IsNullOrEmpty(clientes.Mensaje))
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
                    else if (cliente.Errores != null && !string.IsNullOrEmpty(cliente.Mensaje))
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
        //Actualizar cliente
            public static WebApplication ActualizarClienteEndPoint(this WebApplication app)
            {
                app.MapPut("/cliente/actualizar", async (ActualizarClienteSolicitud request, IActualizarClienteControlador controller) =>
                {
                    var result = await controller.ActualizarCliente(request);

                    if (result.ErroresValidacion != null && result.ErroresValidacion.Any())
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
            

        // Borrar cliente
            public static WebApplication EliminarClienteEndPoint(this WebApplication app)
            {
                app.MapPut("/cliente/borrar/{id}", async (IEliminarClienteControlador controller, int id) =>// recibe el id del cliente a eliminar
                {
                    var cliente = await controller.EliminarCliente(id);//le pasa el id al controlador para que elimine el cliente
                    if (cliente == null)
                    {
                        return Results.StatusCode(StatusCodes.Status500InternalServerError);

                    }
                    else if (cliente.Errores != null && cliente.Errores.Count > 0)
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


        // Restaurar cliente
            public static WebApplication RestaurarClienteEndPoint(this WebApplication app)
            {
                app.MapPut("/cliente/restaurar/{id}", async (IRestaurarClienteControlador controller, int id) =>
                {
                    var result = await controller.RestaurarCliente(id);

                    if (!string.IsNullOrEmpty(result.Mensaje) && result.IdClienteRestaurado == null)
                    return Results.BadRequest(result);

                        return Results.Ok(result);
                });

                return app;
            }

        }


}


