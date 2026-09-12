using Microsoft.Extensions.DependencyInjection;
using PracticaCasosDeUso.CasosDeUso;
using PracticaPresentadores.ClientePresentadores;
using PracticaPresentadores.PedidoPresentadores;
using PracticaPresentadores.TipoProductoPresentadores;
using PracticaPresentadores.UsuarioPresentadores;
using PracticaReglasDeNegocio.Interfaces.Controladores.UsuarioControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PedidoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UsuarioPuertosDeSalida;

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

                services.AddScoped<ICrearUsuarioPuertoDeSalida, CrearUsuarioPresentador>();
                services.AddScoped<IActualizarUsuarioPuertoDeSalida, ActualizarUsuarioPresentador>();
                services.AddScoped<IBorrarUsuarioPuertoDeSalida, BorrarUsuarioPresentador>();
                services.AddScoped<IObtenerUsuarioPorIdPuertoDeSalida, ObtenerUsuarioPorIdPresentador>();
                services.AddScoped<IObtenerTodosUsuariosPuertoDeSalida, ObtenerTodosUsuariosPresentador>();
                services.AddScoped<ILoginPuertoDeSalida, LoginPresentador>();

            return services;

            }
        

    }
}
