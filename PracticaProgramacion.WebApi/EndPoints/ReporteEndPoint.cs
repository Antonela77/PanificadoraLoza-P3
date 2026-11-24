using PracticaReglasDeNegocio.Interfaces.Controladores.ReporteControladores;

namespace PracticaProgramacion.WebApi.EndPoints
{
    public static class ReporteEndPoints
    {
        public static WebApplication ObtenerReporteEndPoint(this WebApplication app)
        {
            app.MapGet("/reporte", async (IObtenerReporteControlador controller) =>
            {
                var result = await controller.ObtenerReporte();

                if (result == null)
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                else if (result.Errores.Any())
                    return Results.BadRequest(result);
                else
                    return Results.Ok(result);
            });

            return app;
        }
    }
}