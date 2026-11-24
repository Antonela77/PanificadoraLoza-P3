using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores;

namespace PracticaProgramacion.WebApi.EndPoints
{
    public static class TipoProductoEndPoint
    {
        // Crear tipo producto 
        public static WebApplication CrearTipoProductoEndPoint(this WebApplication app) // se crea el endpoint para crear tipo que va a ser de tipo WebApplication y app es el parametro que recibe
        {
            app.MapPost("/crear/tipoproducto", async (CrearTipoProductoSolicitudDTO request, ICrearTipoProductoControlador controller) =>

            {
                var result = await controller.CrearTipoProducto(request);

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

        // Obtener todos los tipos de productos
        public static WebApplication ObtenerTodosTiposProductoEndPoint(this WebApplication app)
        {
            app.MapGet("/tiposproductos", async (IObtenerTodosTipoProductoControlador controller) =>
            {
                var tiposProductos = await controller.ObtenerTodosTipoProducto();

                if (tiposProductos == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
                else if (tiposProductos.Errores != null && !string.IsNullOrEmpty(tiposProductos.Mensaje))
                {
                    return Results.BadRequest(tiposProductos);
                }
                else
                {
                    return Results.Ok(tiposProductos);
                }
            });

            return app;
        }

        // Obtener tipo de producto por ID
        public static WebApplication ObtenerTipoProductoPorIdEndPoint(this WebApplication app)
        {
            app.MapGet("/tipoproducto/{id}", async (IObtenerTipoProductoPorIdControlador controller, int id) =>
            {
                var tipoProducto = await controller.ObtenerTipoProductoPorId(id);

                if (tipoProducto == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);

                }
                else if (tipoProducto.Errores != null && !string.IsNullOrEmpty(tipoProducto.Mensaje))
                {
                    return Results.BadRequest(tipoProducto);

                }
                else
                {
                    return Results.Ok(tipoProducto);
                }
            });

            return app;
        }
        //Actualizar tipo de producto
        public static WebApplication ActualizarTipoProductoEndPoint(this WebApplication app)
        {
            app.MapPut("/tipoproducto/actualizar", async (ActualizarTipoProductoSolicitud request, IActualizarTipoProductoControlador controller) =>
            {
                var result = await controller.ActualizarTipoProducto(request);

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


        // Borrar tipo de producto por ID
        public static WebApplication EliminarTipoProductoEndPoint(this WebApplication app)
        {
            app.MapPut("/tipoproducto/borrar/{id}", async (IEliminarTipoProductoControlador controller, int id) =>// recibe el id del tipo de producto a eliminar
            {
                var tipoProducto = await controller.EliminarTipoProducto(id);//le pasa el id al controlador para que elimine el tipo de producto
                if (tipoProducto == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);

                }
                else if (tipoProducto.Errores != null && tipoProducto.Errores.Count > 0)
                {
                    return Results.BadRequest(tipoProducto);
                }
                else
                {
                    return Results.Ok(tipoProducto);
                }
            });
            return app;


        }

        public static void GuardarProductoEndPoint(this WebApplication app)
        {
            app.MapPost("/producto/guardar", async (GuardarProductoSolicitudDTO request, IGuardarProductoControlador controller) =>
            {
                var r = await controller.GuardarProducto(request);
                return r.ErroresValidacion.Any() ? Results.BadRequest(r) : Results.Ok(r);
            });
        }
    }
}
