using Microsoft.Extensions.DependencyInjection;
using PracticaPresentadores.ClientePresentadores;
using PracticaPresentadores.PedidoPresentadores;
using PracticaPresentadores.RecetaPresentadores;
using PracticaPresentadores.TipoProductoPresentadores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;

namespace ClientePresentadores
{
    public static class ContenedorDeDependencias
    {
        public static IServiceCollection AddServicesPresentador(this IServiceCollection services)
        {
            services.AddScoped<ICrearClientePuertoDeSalida, CrearClientePresentador>();
            services.AddScoped<IEliminarClientePuertoDeSalida, BorrarClientePresentador>();
            services.AddScoped<IActualizarClientePuertoDeSalida, ActualizarClientePresentador>();
            services.AddScoped<IObtenerClientePorIdPuertoDeSalida, ObtenerClientePorIdPresentador>();
            services.AddScoped<IObtenerTodosClientesPuertoDeSalida, ObtenerTodosClientesPresentador>();

            services.AddScoped<IEliminarTipoProductoPuertoDeSalida, EliminarTipoProductoPresentador>();
            services.AddScoped<IActualizarTipoProductoPuertoDeSalida, ActualizarTipoProductoPresentador>();
            services.AddScoped<IObtenerTipoProductoPorIdPuertoDeSalida, ObtenerTipoProductoPorIdPresentador>();
            services.AddScoped<IObtenerTodosTipoProductoPuertoDeSalida, ObtenerTodosTipoProductoPresentador>();
            services.AddScoped<ICrearTipoProductoPuertoDeSalida, CrearTipoProductoPresentador>();

            services.AddScoped<ICrearPedidoPuertoDeSalida, CrearPedidoPresentador>();
            services.AddScoped<IObtenerPedidoPorIdPuertoDeSalida, ObtenerPedidoPorIdPresentador>();
            services.AddScoped<IObtenerTodosPedidoPuertoDeSalida, ObtenerTodosPedidoPresentador>();
            services.AddScoped<IActualizarPedidoPuertoDeSalida, ActualizarPedidoPresentador>();
            services.AddScoped<IEliminarPedidoPuertoDeSalida, EliminarPedidoPresentador>();
            services.AddScoped<IObtenerDetallePedidoPuertoDeSalida, ObtenerDetallePedidoPresentador>();

            // Receta
            services.AddScoped<IObtenerTodasRecetasPuertoDeSalida, ObtenerTodasRecetasPresentador>();
            services.AddScoped<IObtenerRecetaPorIdPuertoDeSalida, ObtenerRecetaPorIdPresentador>();
            services.AddScoped<ICrearRecetaPuertoDeSalida, CrearRecetaPresentador>();
            services.AddScoped<IActualizarRecetaPuertoDeSalida, ActualizarRecetaPresentador>();
            services.AddScoped<IEliminarRecetaPuertoDeSalida, EliminarRecetaPresentador>();

            // Ingrediente
            services.AddScoped<ICrearIngredientePuertoDeSalida, CrearIngredientePresentador>();
            services.AddScoped<IActualizarIngredientePuertoDeSalida, ActualizarIngredientePresentador>();
            services.AddScoped<IEliminarIngredientePuertoDeSalida, EliminarIngredientePresentador>();

            return services;
        }
    }
}