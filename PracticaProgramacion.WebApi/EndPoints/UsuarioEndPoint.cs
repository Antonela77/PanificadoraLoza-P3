using Microsoft.AspNetCore.Mvc;
using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.DTOs.UsuarioDTO;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.ClienteControladores;
using PracticaReglasDeNegocio.Interfaces.Controladores.UsuarioControladores;

namespace PracticaProgramacion.WebApi.EndPoints
{
    public static class UsuarioEndPoints
    {
        // Crear usuario 
        public static WebApplication CrearUsuarioEndPoint(this WebApplication app) // se crea el endpoint para crear usuario que va a ser de tipo WebApplication y app es el parametro que recibe
        {
            app.MapPost("/crear/usuario", async (CrearUsuarioSolicitudDTO request, ICrearUsuarioControlador controller) =>

            {
                var result = await controller.CrearUsuario(request);

                if (result.Errores.Any())
                    return Results.BadRequest(result);
                else
                {
                    return Results.Ok(result);
                }

            });

            return app;
        }
     
        // Obtener todos los usuarios
        public static WebApplication ObtenerTodosUsuariosEndPoint(this WebApplication app)
        {
            app.MapGet("/usuarios", async (IObtenerTodosUsuariosControlador controller) =>
            {
                var result = await controller.ObtenerTodosUsuarios();

                if (result == null)
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                else if (result.Errores.Any())
                    return Results.BadRequest(result);
                else
                    return Results.Ok(result);
                //var usuarios = await controller.ObtenerTodosUsuarios();
                //if (usuarios == null)
                //{
                //    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                //}
                //else if (usuarios.Errores != null && !string.IsNullOrEmpty(usuarios.Mensaje))
                //{
                //    return Results.BadRequest(usuarios);
                //}
                //else
                //{
                //    return Results.Ok(usuarios);
                //}
            });

            return app;
        }

        // Obtener usuario por ID
        public static WebApplication ObtenerUsuarioPorIdEndPoint(this WebApplication app)
        {
            app.MapGet("/usuario/{id}", async (IObtenerUsuarioPorIdControlador controller, int id) =>
            {
                var usuario = await controller.ObtenerUsuarioPorId(id);
                if (usuario == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
                else if (usuario.Errores != null && usuario.Errores.Any())
                {
                    return Results.BadRequest(usuario);
                }
                else
                {
                    return Results.Ok(usuario);
                }
            });

            return app;
        }
        //Actualizar usuario
        public static WebApplication ActualizarUsuarioEndPoint(this WebApplication app)
        {
            app.MapPut("/usuario/actualizar", async (ActualizarUsuarioSolicitudDTO request, IActualizarUsuarioControlador controller) =>
            {
                var result = await controller.ActualizarUsuario(request);

                if ((result.Errores != null && result.Errores.Any())
                    || (result.ErroresValidacion != null && result.ErroresValidacion.Any()))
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


        // Borrar usuario
        public static WebApplication EliminarUsuarioEndPoint(this WebApplication app)
        {
            app.MapPut("/usuario/borrar/{id}", async (IBorrarUsuarioControlador controller, int id) =>// recibe el id del usuario a eliminar
            {
                var usuario = await controller.BorrarUsuario(id);//le pasa el id al controlador para que elimine el usuario
                if (usuario == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);

                }
                else if (usuario.Errores != null && usuario.Errores.Count > 0)
                {
                    return Results.BadRequest(usuario);
                }
                else
                {
                    return Results.Ok(usuario);
                }
            });
            return app;
        }

        // Login
        public static WebApplication LoginEndPoint(this WebApplication app)
        {
            app.MapPost("/usuario/login", async (LoginSolicitudDTO request, ILoginControlador controller) =>
            {
                var result = await controller.Login(request);

                if (result.Errores.Any())
                    return Results.Unauthorized();
                else
                    return Results.Ok(result);
            });
            return app;
        }

    }
}


