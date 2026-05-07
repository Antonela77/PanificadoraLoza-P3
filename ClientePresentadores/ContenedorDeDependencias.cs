using Microsoft.Extensions.DependencyInjection;
using PracticaPresentadores.ClientePresentadores;
using PracticaPresentadores.PedidoPresentadores;
using PracticaPresentadores.TipoProductoPresentadores;
using PracticaPresentadores.UnidadVentaPresentadores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida;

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

            services.AddScoped<ICrearUnidadVentaPuertoDeSalida, CrearUnidadVentaPresentador>();
            services.AddScoped<IObtenerUnidadesVentaPuertoDeSalida, ObtenerUnidadesVentaPresentador>();
            services.AddScoped<IActualizarUnidadVentaPuertoDeSalida, ActualizarUnidadVentaPresentador>();
            services.AddScoped<IEliminarUnidadVentaPuertoDeSalida, EliminarUnidadVentaPresentador>();

            services.AddScoped<CrearUnidadVentaPresentador>();
            services.AddScoped<ObtenerUnidadesVentaPresentador>();
            services.AddScoped<ActualizarUnidadVentaPresentador>();
            services.AddScoped<EliminarUnidadVentaPresentador>();
            return services;

        }


    }
}
