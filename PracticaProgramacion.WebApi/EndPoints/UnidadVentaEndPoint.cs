using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;
using PracticaReglasDeNegocio.Interfaces.Controladores.UnidadVentaControladores;

namespace PracticaProgramacion.WebApi.EndPoints
{
    public static class UnidadVentaEndPoint
    {
        // crear unidad de venta
        public static WebApplication CrearUnidadVentaEndPoint(this WebApplication app)
        {
            app.MapPost("/unidadventa/crear", async (
                CrearUnidadVentaDTO request,
                ICrearUnidadVentaControlador controller) =>
            {
                var result = await controller.CrearUnidadVenta(request);

                if (result.ErroresValidacion.Any())
                    return Results.BadRequest(result);

                return Results.Ok(result);
            });

            return app;
        }

        // obtener todas las unidades de venta de un tipo de producto
        public static WebApplication ObtenerUnidadesVentaEndPoint(this WebApplication app)
        {
            app.MapGet("/unidadventa/porproducto/{idTipoProducto}", async (
                int idTipoProducto,
                IObtenerUnidadesVentaControlador controller) =>
            {
                var result = await controller.ObtenerUnidadesVenta(idTipoProducto);

                if (result.Errores.Any())
                    return Results.BadRequest(result);

                return Results.Ok(result);
            });

            return app;
        }

        // actualizar precio de una unidad de venta
        public static WebApplication ActualizarUnidadVentaEndPoint(this WebApplication app)
        {
            app.MapPut("/unidadventa/actualizar", async (
                ActualizarUnidadVentaDTO request,
                IActualizarUnidadVentaControlador controller) =>
            {
                var result = await controller.ActualizarUnidadVenta(request);

                if (result.ErroresValidacion.Any())
                    return Results.BadRequest(result);

                return Results.Ok(result);
            });

            return app;
        }

        // eliminar unidad de venta
        public static WebApplication EliminarUnidadVentaEndPoint(this WebApplication app)
        {
            app.MapPut("/unidadventa/borrar/{id}", async (
                int id,
                IEliminarUnidadVentaControlador controller) =>
            {
                var result = await controller.EliminarUnidadVenta(id);

                if (result.Errores.Any())
                    return Results.BadRequest(result);

                return Results.Ok(result);
            });

            return app;
        }
    }
}