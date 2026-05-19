using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Interfaces.Controladores.IngredienteControladores;

namespace PracticaProgramacion.WebApi.EndPoints
{
    public static class Ingrediente
    {

        public static WebApplication CrearIngredienteEndPoint(this WebApplication app)
        {
            app.MapPost("/ingrediente/crear", async (
                CrearIngredienteSolicitudDTO request,
                ICrearIngredienteControlador controller) =>
            {
                var result = await controller.CrearIngrediente(request);

                if (result.ErroresValidacion != null && result.ErroresValidacion.Any())
                    return Results.BadRequest(result);

                return Results.Ok(result);
            });

            return app;
        }

        public static WebApplication ActualizarIngredienteEndPoint(this WebApplication app)
        {
            app.MapPut("/ingrediente/actualizar", async (
                ActualizarIngredienteSolicitudDTO request,
                IActualizarIngredienteControlador controller) =>
            {
                var result = await controller.ActualizarIngrediente(request);

                if (result.Errores != null && result.Errores.Any())
                    return Results.BadRequest(result);

                return Results.Ok(result);
            });

            return app;
        }

        public static WebApplication EliminarIngredienteEndPoint(this WebApplication app)
        {
            app.MapPut("/ingrediente/borrar/{id}", async (
                int id,
                IEliminarIngredienteControlador controller) =>
            {
                var result = await controller.EliminarIngrediente(id);
                return Results.Ok(result);
            });

            return app;
        }
    }
}