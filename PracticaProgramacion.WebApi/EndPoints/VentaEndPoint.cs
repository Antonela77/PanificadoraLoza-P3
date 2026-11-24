using PracticaReglasDeNegocio.DTOs.VentaDTOs;
using PracticaReglasDeNegocio.Interfaces.Controladores.VentaControladores;

namespace PracticaProgramacion.WebApi.EndPoints
{
    public static class VentaEndPoint
    {
        // Listado de ventas
        public static WebApplication ObtenerTodasVentasEndPoint(this WebApplication app)
        {
            app.MapGet("/ventas", async (IObtenerTodasVentasControlador controller) =>
            {
                var resultado = await controller.ObtenerTodasVentas();

                if (resultado == null)
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                else if (resultado.ErroresValidacion != null && resultado.ErroresValidacion.Any())
                    return Results.BadRequest(resultado);
                else
                    return Results.Ok(resultado);
            });

            return app;
        }

        // Detalle de una venta
        public static WebApplication ObtenerVentaPorIdEndPoint(this WebApplication app)
        {
            app.MapGet("/venta/{id}", async (IObtenerVentaPorIdControlador controller, int id) =>
            {
                var resultado = await controller.ObtenerVentaPorId(id);

                if (resultado == null)
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                else if (resultado.ErroresValidacion != null && resultado.ErroresValidacion.Any())
                    return Results.BadRequest(resultado);
                else
                    return Results.Ok(resultado);
            });

            return app;
        }

        // Registrar una venta
        public static WebApplication CrearVentaEndPoint(this WebApplication app)
        {
            app.MapPost("/crear/venta", async (CrearVentaSolicitudDTO request, ICrearVentaControlador controller) =>
            {
                var resultado = await controller.CrearVenta(request);

                if (resultado.ErroresValidacion != null && resultado.ErroresValidacion.Any())
                    return Results.BadRequest(resultado);
                else
                    return Results.Ok(resultado);
            });

            return app;
        }

        // Eliminar una venta: no se borra, queda registrada como anulada (auditoria)
        public static WebApplication EliminarVentaEndPoint(this WebApplication app)
        {
            app.MapPut("/venta/eliminar", async (EliminarVentaSolicitudDTO request, IEliminarVentaControlador controller) =>
            {
                var resultado = await controller.EliminarVenta(request);

                if (resultado.ErroresValidacion != null && resultado.ErroresValidacion.Any())
                    return Results.BadRequest(resultado);
                else
                    return Results.Ok(resultado);
            });

            return app;
        }

        // Editar una venta: conserva su número y queda marcada como editada
        public static WebApplication EditarVentaEndPoint(this WebApplication app)
        {
            app.MapPut("/venta/editar", async (EditarVentaSolicitudDTO request, IEditarVentaControlador controller) =>
            {
                var resultado = await controller.EditarVenta(request);

                if (resultado.ErroresValidacion != null && resultado.ErroresValidacion.Any())
                    return Results.BadRequest(resultado);
                else
                    return Results.Ok(resultado);
            });

            return app;
        }
    }
}
