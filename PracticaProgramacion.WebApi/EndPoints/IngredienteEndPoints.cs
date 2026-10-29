using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Interfaces.Controladores.IngredienteControladores;

namespace PracticaProgramacion.WebApi.EndPoints
{
    public static class IngredienteEndPoint
    {
        // Crear ingrediente
        public static WebApplication CrearIngredienteEndPoint(this WebApplication app)
        {
            app.MapPost("/crear/ingrediente", async (CrearIngredienteSolicitudDTO request, ICrearIngredienteControlador controller) =>
            {
                var result = await controller.CrearIngrediente(request);

                if (result.ErroresValidacion != null && result.ErroresValidacion.Any())
                    return Results.BadRequest(result);
                else
                    return Results.Ok(result);
            });

            return app;
        }

        // Actualizar ingrediente
        public static WebApplication ActualizarIngredienteEndPoint(this WebApplication app)
        {
            app.MapPut("/ingrediente/actualizar", async (ActualizarIngredienteSolicitudDTO request, IActualizarIngredienteControlador controller) =>
            {
                var result = await controller.ActualizarIngrediente(request);

                if (result.Errores != null && result.Errores.Any())
                    return Results.BadRequest(result);
                else
                    return Results.Ok(result);
            });

            return app;
        }

        // Eliminar ingrediente
        public static WebApplication EliminarIngredienteEndPoint(this WebApplication app)
        {
            app.MapPut("/ingrediente/borrar/{id}", async (IEliminarIngredienteControlador controller, int id) =>
            {
                var result = await controller.EliminarIngrediente(id);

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