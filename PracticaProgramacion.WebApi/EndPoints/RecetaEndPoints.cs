using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores;

namespace PracticaProgramacion.WebApi.EndPoints
{
    public static class RecetaEndPoint
    {
        public static WebApplication CrearRecetaEndPoint(this WebApplication app)
        {
            app.MapPost("/receta/crear", async (
                CrearRecetaSolicitudDTO request,
                ICrearRecetaControlador controller) =>
            {
                var result = await controller.CrearReceta(request);

                if (result.ErroresValidacion != null && result.ErroresValidacion.Any())
                    return Results.BadRequest(result);

                return Results.Ok(result);
            });

            return app;
        }

        public static WebApplication ObtenerTodasRecetasEndPoint(this WebApplication app)
        {
            app.MapGet("/recetas", async (IObtenerTodasRecetasControlador controller) =>
            {
                var result = await controller.ObtenerTodasRecetas();
                return Results.Ok(result);
            });

            return app;
        }

        public static WebApplication ObtenerRecetaPorIdEndPoint(this WebApplication app)
        {
            app.MapGet("/receta/{id}", async (
                int id,
                IObtenerRecetaPorIdControlador controller) =>
            {
                var result = await controller.ObtenerRecetaPorId(id);

                if (result.ErroresValidacion != null && result.ErroresValidacion.Any())
                    return Results.NotFound(result);

                return Results.Ok(result);
            });

            return app;
        }

        public static WebApplication ActualizarRecetaEndPoint(this WebApplication app)
        {
            app.MapPut("/receta/actualizar", async (
                ActualizarRecetaSolicitudDTO request,
                IActualizarRecetaControlador controller) =>
            {
                var result = await controller.ActualizarReceta(request);

                if (result.Errores != null && result.Errores.Any())
                    return Results.BadRequest(result);

                return Results.Ok(result);
            });

            return app;
        }

        public static WebApplication EliminarRecetaEndPoint(this WebApplication app)
        {
            app.MapPut("/receta/borrar/{id}", async (
                int id,
                IEliminarRecetaControlador controller) =>
            {
                var result = await controller.EliminarReceta(id);
                return Results.Ok(result);
            });

            return app;
        }
    }
}
