using PracticaReglasDeNegocio.DTOs.PedidoDTOs;
using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores;
using PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores;

namespace PracticaProgramacion.WebApi.EndPoints
{
    public static class PedidoEndPoint
    {
        // Crear pedido 
        public static WebApplication CrearPedidoEndPoint(this WebApplication app) // se crea el endpoint para crear pedido que va a ser de tipo WebApplication y app es el parametro que recibe
        {
            app.MapPost("/crear/pedido", async (CrearPedidoSolicitudDTO request, ICrearPedidoControlador controller) =>

            {
                var result = await controller.CrearPedido(request);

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

        // Obtener todos los pedidos
        public static WebApplication ObtenerTodosPedidosEndPoint(this WebApplication app)
        {
            app.MapGet("/pedidos", async (IObtenerTodosPedidosControlador controller) =>
            {
                var pedidos = await controller.ObtenerTodosPedido();

                if (pedidos == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
                else if (pedidos.Errores != null && !string.IsNullOrEmpty(pedidos.Mensaje))
                {
                    return Results.BadRequest(pedidos);
                }
                else
                {
                    return Results.Ok(pedidos);
                }
            });

            return app;
        }

        // Obtener pedido por ID
        public static WebApplication ObtenerPedidoPorIdEndPoint(this WebApplication app)
        {
            app.MapGet("/pedido/{id}", async (IObtenerPedidoPorIdControlador controller, int id) =>
            {
                var pedido = await controller.ObtenerPedidoPorId(id);

                if (pedido == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);

                }
                else if (pedido.Errores != null && !string.IsNullOrEmpty(pedido.Mensaje))
                {
                    return Results.BadRequest(pedido);

                }
                else
                {
                    return Results.Ok(pedido);
                }
            });

            return app;
        }
        public static WebApplication ObtenerDetallePedidoEndPoint(this WebApplication app)
        {
            app.MapGet("/pedido/{id}/detalle", async (IObtenerDetallePedidoControlador controller, int id) =>
            {
                var detalle = await controller.ObtenerDetallePedido(id);

                if (detalle == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
                
                else if (detalle.Errores != null && detalle.Errores.Any())
                {
                    return Results.BadRequest(detalle);
                }

                else
                {
                    return Results.Ok(detalle);
                }
            });

            return app;
        }

               
        
        //Actualizar pedido
        public static WebApplication ActualizarPedidoEndPoint(this WebApplication app)
        {
            app.MapPut("/pedido/actualizar", async (ActualizarPedidoSolicitud request, IActualizarPedidoControlador controller) =>
            {
                var result = await controller.ActualizarPedido(request);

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


        // Borrar pedido por ID
        public static WebApplication EliminarPedidoEndPoint(this WebApplication app)
        {
            app.MapPut("/pedido/borrar/{id}", async (IEliminarPedidoControlador controller, int id) =>// recibe el id del pedido a eliminar
            {
                var pedido = await controller.EliminarPedido(id);//le pasa el id al controlador para que elimine el pedido
                if (pedido == null)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);

                }
                else if (pedido.Errores != null && pedido.Errores.Count > 0)
                {
                    return Results.BadRequest(pedido);
                }
                else
                {
                    return Results.Ok(pedido);
                }
            });
            return app;
        }
    }
}
