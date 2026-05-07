using Microsoft.Extensions.DependencyInjection;
using PracticaCasosDeUso.CasosDeUso.UnidadVentaCasoDeUso;
using PracticaControladores.ClienteControladores;
using PracticaControladores.PedidoControladores;
using PracticaControladores.TipoProductoControladores;
using PracticaControladores.UnidadVentaControladores;
using PracticaPresentadores.UnidadVentaPresentadores;
using PracticaReglasDeNegocio.Interfaces.Controladores.ClienteControladores;
using PracticaReglasDeNegocio.Interfaces.Controladores.PedidoControladores;
using PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores;
using PracticaReglasDeNegocio.Interfaces.Controladores.UnidadVentaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using PracticaRepositorio.Repositorios.UnidadVentaRepositorio;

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


            services.AddScoped<ICrearTipoProductoControlador, CrearTipoProductoControlador>();
            services.AddScoped<IEliminarTipoProductoControlador, EliminarTipoProductoControlador>();
            services.AddScoped<IActualizarTipoProductoControlador, ActualizarTipoProductoControlador>();
            services.AddScoped<IObtenerTipoProductoPorIdControlador, ObtenerTipoProductoPorIdControlador>();
            services.AddScoped<IObtenerTodosTipoProductoControlador, ObtenerTodosTipoProductoControlador>();

            services.AddScoped<ICrearPedidoControlador, CrearPedidoControlador>();
            services.AddScoped<IObtenerPedidoPorIdControlador, ObtenerPorIdPedidoControlador>();
            services.AddScoped<IObtenerTodosPedidosControlador, ObtenerTodosPedidoControlador>();
            services.AddScoped<IEliminarPedidoControlador, EliminarPedidoControlador>();
            services.AddScoped<IActualizarPedidoControlador, ActualizarPedidoControlador>();
            services.AddScoped<IObtenerDetallePedidoControlador, ObtenerDetallePedidoControlador>();

            // UnidadVenta — casos de uso
            services.AddScoped<ICrearUnidadVentaPuertoDeEntrada, CrearUnidadVentaCasoDeUso>();
            services.AddScoped<IObtenerUnidadesVentaPuertoDeEntrada, ObtenerUnidadesVentaCasoDeUso>();
            services.AddScoped<IActualizarUnidadVentaPuertoDeEntrada, ActualizarUnidadVentaCasoDeUso>();
            services.AddScoped<IEliminarUnidadVentaPuertoDeEntrada, EliminarUnidadVentaCasoDeUso>();

            // UnidadVenta — presentadores
            services.AddScoped<CrearUnidadVentaPresentador>();
            services.AddScoped<ObtenerUnidadesVentaPresentador>();
            services.AddScoped<ActualizarUnidadVentaPresentador>();
            services.AddScoped<EliminarUnidadVentaPresentador>();

            // UnidadVenta — controladores
            services.AddScoped<ICrearUnidadVentaControlador, CrearUnidadVentaControlador>();
            services.AddScoped<IObtenerUnidadesVentaControlador, ObtenerUnidadesVentaControlador>();
            services.AddScoped<IActualizarUnidadVentaControlador, ActualizarUnidadVentaControlador>();
            services.AddScoped<IEliminarUnidadVentaControlador, EliminarUnidadVentaControlador>();

            // UnidadVenta — repositorio
            services.AddScoped<IUnidadVentaRepositorio, UnidadVentaRepositorio>();
            return services;

        }
    }
}
