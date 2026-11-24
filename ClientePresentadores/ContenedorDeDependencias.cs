using Microsoft.Extensions.DependencyInjection;
using PracticaPresentadores.ClientePresentadores;
using PracticaPresentadores.PedidoPresentadores;
using PracticaPresentadores.ReportePresentadores;
using PracticaPresentadores.RecetaPresentadores;
using PracticaPresentadores.TipoProductoPresentadores;
using PracticaPresentadores.UnidadVentaPresentadores;
using PracticaPresentadores.UsuarioPresentadores;
using PracticaPresentadores.VentaPresentadores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ReportePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;

namespace ClientePresentadores
{
    public static class ContenedorDeDependencias
    {
        public static IServiceCollection AddServicesPresentador(this IServiceCollection services)
        {
            services.AddScoped<IRestaurarClientePuertoDeSalida, RestaurarClientePresentador>();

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
            services.AddScoped<GuardarProductoPresentador>();
            services.AddScoped<IGuardarProductoPuertoDeSalida>(sp => sp.GetRequiredService<GuardarProductoPresentador>());

            services.AddScoped<ICrearPedidoPuertoDeSalida, CrearPedidoPresentador>();
            services.AddScoped<IObtenerPedidoPorIdPuertoDeSalida, ObtenerPedidoPorIdPresentador>();
            services.AddScoped<IObtenerTodosPedidoPuertoDeSalida, ObtenerTodosPedidoPresentador>();
            services.AddScoped<IActualizarPedidoPuertoDeSalida, ActualizarPedidoPresentador>();
            services.AddScoped<IEliminarPedidoPuertoDeSalida, EliminarPedidoPresentador>();
            services.AddScoped<IObtenerDetallePedidoPuertoDeSalida, ObtenerDetallePedidoPresentador>();

            services.AddScoped<ICrearUsuarioPuertoDeSalida, CrearUsuarioPresentador>();
            services.AddScoped<IActualizarUsuarioPuertoDeSalida, ActualizarUsuarioPresentador>();
            services.AddScoped<IBorrarUsuarioPuertoDeSalida, BorrarUsuarioPresentador>();
            services.AddScoped<IObtenerUsuarioPorIdPuertoDeSalida, ObtenerUsuarioPorIdPresentador>();
            services.AddScoped<IObtenerTodosUsuariosPuertoDeSalida, ObtenerTodosUsuariosPresentador>();
            services.AddScoped<ILoginPuertoDeSalida, LoginPresentador>();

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

            // UnidadVenta
            services.AddScoped<CrearUnidadVentaPresentador>();
            services.AddScoped<ICrearUnidadVentaPuertoDeSalida>(sp =>
                sp.GetRequiredService<CrearUnidadVentaPresentador>());

            services.AddScoped<ObtenerUnidadesVentaPresentador>();
            services.AddScoped<IObtenerUnidadesVentaPuertoDeSalida>(sp =>
                sp.GetRequiredService<ObtenerUnidadesVentaPresentador>());

            services.AddScoped<ActualizarUnidadVentaPresentador>();
            services.AddScoped<IActualizarUnidadVentaPuertoDeSalida>(sp =>
                sp.GetRequiredService<ActualizarUnidadVentaPresentador>());

            services.AddScoped<EliminarUnidadVentaPresentador>();
            services.AddScoped<IEliminarUnidadVentaPuertoDeSalida>(sp =>
                sp.GetRequiredService<EliminarUnidadVentaPresentador>());

            services.AddScoped<IObtenerReportePuertoDeSalida, ReportePresentador>();
            // Venta
            services.AddScoped<IObtenerTodasVentasPuertoDeSalida, ObtenerTodasVentasPresentador>();
            services.AddScoped<IObtenerVentaPorIdPuertoDeSalida, ObtenerVentaPorIdPresentador>();
            services.AddScoped<ICrearVentaPuertoDeSalida, CrearVentaPresentador>();
            services.AddScoped<IEliminarVentaPuertoDeSalida, EliminarVentaPresentador>();
            services.AddScoped<EditarVentaPresentador>();
            services.AddScoped<IEditarVentaPuertoDeSalida>(sp =>
                sp.GetRequiredService<EditarVentaPresentador>());

            return services;
        }
    }
}