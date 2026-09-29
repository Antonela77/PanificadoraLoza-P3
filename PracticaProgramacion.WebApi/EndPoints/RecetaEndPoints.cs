using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores;

namespace PracticaProgramacion.WebApi.EndPoints
{
    public static class RecetaEndPoint
    {
        // Obtener todas las recetas
        public static WebApplication ObtenerTodasRecetasEndPoint(this WebApplication app)
        {
            app.MapGet("/recetas", async (IObtenerTodasRecetasControlador controller) =>
            {
                var recetas = await controller.ObtenerTodasRecetas();

                if (recetas == null)
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                else if (recetas.Errores != null && !string.IsNullOrEmpty(recetas.Mensaje))
                    return Results.BadRequest(recetas);
                else
                    return Results.Ok(recetas);
            });

            return app;
        }

        // Obtener receta por ID
        public static WebApplication ObtenerRecetaPorIdEndPoint(this WebApplication app)
        {
            app.MapGet("/receta/{id}", async (IObtenerRecetaPorIdControlador controller, int id) =>
            {
                var receta = await controller.ObtenerRecetaPorId(id);

                if (receta == null)
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                else if (receta.ErroresValidacion != null && receta.ErroresValidacion.Any())
                    return Results.BadRequest(receta);
                else
                    return Results.Ok(receta);
            });

            return app;
        }

        // Crear receta
        public static WebApplication CrearRecetaEndPoint(this WebApplication app)
        {
            app.MapPost("/crear/receta", async (CrearRecetaSolicitudDTO request, ICrearRecetaControlador controller) =>
            {
                var result = await controller.CrearReceta(request);

                if (result.ErroresValidacion != null && result.ErroresValidacion.Any())
                    return Results.BadRequest(result);
                else
                    return Results.Ok(result);
            });

            return app;
        }

        // Actualizar receta
        public static WebApplication ActualizarRecetaEndPoint(this WebApplication app)
        {
            app.MapPut("/receta/actualizar", async (ActualizarRecetaSolicitudDTO request, IActualizarRecetaControlador controller) =>
            {
                var result = await controller.ActualizarReceta(request);

                if (result.Errores != null && result.Errores.Any())
                    return Results.BadRequest(result);
                else
                    return Results.Ok(result);
            });

            return app;
        }

        // Eliminar receta
        public static WebApplication EliminarRecetaEndPoint(this WebApplication app)
        {
            app.MapPut("/receta/borrar/{id}", async (IEliminarRecetaControlador controller, int id) =>
            {
                var result = await controller.EliminarReceta(id);

                if (result == null)
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                else if (result.Errores != null && result.Errores.Count > 0)
                    return Results.BadRequest(result);
                else
                    return Results.Ok(result);
            });

            return app;
        }
    }
}