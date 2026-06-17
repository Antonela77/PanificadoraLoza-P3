using Microsoft.Extensions.DependencyInjection;
using PracticaControladores.ClienteControladores;
using PracticaControladores.IngredienteControladores;
using PracticaControladores.PedidoControladores;
using PracticaControladores.RecetaControladores;
using PracticaControladores.TipoProductoControladores;
using PracticaControladores.UnidadVentaControladores;
using PracticaReglasDeNegocio.Interfaces.Controladores.ClienteControladores;
using PracticaReglasDeNegocio.Interfaces.Controladores.IngredienteControladores;
using PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores;
using PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores;
using PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores;
using PracticaReglasDeNegocio.Interfaces.Controladores.UnidadVentaControladores;

namespace PracticaControladores
{
    public static class ContenedorDeDependencias
    {
        public static IServiceCollection AddServicesControlador(this IServiceCollection services)
        {
            services.AddScoped<ICrearClienteControlador, CrearClienteControlador>();
            services.AddScoped<IEliminarClienteControlador, EliminarClienteControlador>();
            services.AddScoped<IActualizarClienteControlador, ActualizarClienteControlador>();
            services.AddScoped<IObtenerClientePorIdControlador, ObtenerClientePorIdControlador>();
            services.AddScoped<IObtenerTodosClientesControlador, ObtenerTodosClientesControlador>();
            services.AddScoped<IRestaurarClienteControlador, RestaurarClienteControlador>();


            services.AddScoped<ICrearTipoProductoControlador, CrearTipoProductoControlador>();
            services.AddScoped<IEliminarTipoProductoControlador, EliminarTipoProductoControlador>();
            services.AddScoped<IActualizarTipoProductoControlador, ActualizarTipoProductoControlador>();
            services.AddScoped<IObtenerTipoProductoPorIdControlador, ObtenerTipoProductoPorIdControlador>();
            services.AddScoped<IObtenerTodosTipoProductoControlador, ObtenerTodosTipoProductoControlador>();

            services.AddScoped<ICrearPedidoControlador, CrearPedidoControlador>();
            services.AddScoped<IObtenerPedidoPorIdControlador, ObtenerPorIdPedidoControlador>();
            services.AddScoped<IObtenerTodosPedidosControlador, ObtenerTodosPedidoControlador>();
            services.AddScoped<IActualizarPedidoControlador, ActualizarPedidoControlador>();
            services.AddScoped<IEliminarPedidoControlador, EliminarPedidoControlador>();
            services.AddScoped<IObtenerDetallePedidoControlador, ObtenerDetallePedidoControlador>();

            // UnidadVenta — controladores
            services.AddScoped<ICrearUnidadVentaControlador, CrearUnidadVentaControlador>();
            services.AddScoped<IObtenerUnidadesVentaControlador, ObtenerUnidadesVentaControlador>();
            services.AddScoped<IActualizarUnidadVentaControlador, ActualizarUnidadVentaControlador>();
            services.AddScoped<IEliminarUnidadVentaControlador, EliminarUnidadVentaControlador>();

            // Receta
            services.AddScoped<IObtenerTodasRecetasControlador, ObtenerTodasRecetasControlador>();
            services.AddScoped<IObtenerRecetaPorIdControlador, ObtenerRecetaPorIdControlador>();
            services.AddScoped<ICrearRecetaControlador, CrearRecetaControlador>();
            services.AddScoped<IActualizarRecetaControlador, ActualizarRecetaControlador>();
            services.AddScoped<IEliminarRecetaControlador, EliminarRecetaControlador>();

            // Ingrediente
            services.AddScoped<ICrearIngredienteControlador, CrearIngredienteControlador>();
            services.AddScoped<IActualizarIngredienteControlador, ActualizarIngredienteControlador>();
            services.AddScoped<IEliminarIngredienteControlador, EliminarIngredienteControlador>();


            return services;
        }
    }
}