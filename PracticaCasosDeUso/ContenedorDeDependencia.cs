using Microsoft.Extensions.DependencyInjection;
using PracticaCasosDeUso.CasosDeUso.ClienteCasosDeUso;
using PracticaCasosDeUso.CasosDeUso.PedidoCasoDeUso;
using PracticaCasosDeUso.CasosDeUso.ReporteCasosDeUso;
using PracticaCasosDeUso.CasosDeUso.RecetaCasosDeUso;
using PracticaCasosDeUso.CasosDeUso.TipoProductoCasosDeUso;
using PracticaCasosDeUso.CasosDeUso.UnidadVentaCasoDeUso;
using PracticaCasosDeUso.CasosDeUso.UsuarioCasosDeUso;
using PracticaCasosDeUso.CasosDeUso.VentaCasosDeUso;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.PedidoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ReportePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UsuarioPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada;

namespace PracticaCasosDeUso
{
    public static class ContenedorDeDependencia
    {
        public static IServiceCollection AddServicesCasosDeUso(this IServiceCollection services)
        {
            services.AddScoped<ICrearClientePuertoDeEntrada, CrearClienteCasoDeUso>();
            services.AddScoped<IEliminarClientePuertoDeEntrada, EliminarClienteCasoDeUso>();
            services.AddScoped<IActualizarClientePuertoDeEntrada, ActualizarClienteCasoDeUso>();
            services.AddScoped<IObtenerClientePorIdPuertoDeEntrada, ObtenerClientePorIdCasoDeUso>();
            services.AddScoped<IObtenerTodosClientesPuertoDeEntrada, ObtenerTodosClientesCasoDeUso>();

            services.AddScoped<IRestaurarClientePuertoDeEntrada, RestaurarClienteCasoDeUso>();

            services.AddScoped<ICrearTipoProductoPuertoDeEntrada, CrearTipoProductoCasoDeUso>();
            services.AddScoped<IActualizarTipoProductoPuertoDeEntrada, ActualizarTipoProductoCasoDeUso>();
            services.AddScoped<IEliminarTipoProductoPuertoDeEntrada, EliminarTipoProductoCasoDeUso>();
            services.AddScoped<IObtenerTipoProductoPorIdPuertoDeEntrada, ObtenerTipoProductoPorIdCasoDeUso>();
            services.AddScoped<IObtenerTodosTipoProductoPuertoDeEntrada, ObtenerTodosTipoProductoCasoDeUso>();
            services.AddScoped<IGuardarProductoPuertoDeEntrada, GuardarProductoCasoDeUso>();

            services.AddScoped<ICrearPedidoPuertoDeEntrada, CrearPedidoCasoDeUso>();
            services.AddScoped<IObtenerPedidoPorIdPuertoDeEntrada, ObtenerPedidoPorIdCasoDeUso>();
            services.AddScoped<IObtenerTodosPedidoPuertoDeEntrada, ObtenerTodosPedidoCasoDeUso>();
            services.AddScoped<IActualizarPedidoPuertoDeEntrada, ActualizarEstadoPedidoCasoDeUso>();
            services.AddScoped<IEliminarPedidoPuertoDeEntrada, EliminarPedidoCasoDeUso>();
            services.AddScoped<IObtenerDetallePedidoPuertoDeEntrada, ObtenerDetallePedidoCasoDeUso>();

            services.AddScoped<ICrearUsuarioPuertoDeEntrada, CrearUsuarioCasoDeUso>();
            services.AddScoped<IObtenerTodosUsuariosPuertoDeEntrada, ObtenerTodosUsuariosCasoDeUso>();
            services.AddScoped<IObtenerUsuarioPorIdPuertoDeEntrada, ObtenerUsuarioPorIdCasoDeUso>();
            services.AddScoped<IActualizarUsuarioPuertoDeEntrada, ActualizarUsuarioCasoDeUso>();
            services.AddScoped<IBorrarUsuarioPuertoDeEntrada, BorrarUsuarioCasoDeUso>();
            services.AddScoped<ILoginPuertoDeEntrada, LoginCasoDeUso>();

            services.AddScoped<ICrearUnidadVentaPuertoDeEntrada, CrearUnidadVentaCasoDeUso>();
            services.AddScoped<IObtenerUnidadesVentaPuertoDeEntrada, ObtenerUnidadesVentaCasoDeUso>();
            services.AddScoped<IActualizarUnidadVentaPuertoDeEntrada, ActualizarUnidadVentaCasoDeUso>();
            services.AddScoped<IEliminarUnidadVentaPuertoDeEntrada, EliminarUnidadVentaCasoDeUso>();

            services.AddScoped<IObtenerReportePuertoDeEntrada, ObtenerReporteCasoDeUso>();

        

            // Receta
            services.AddScoped<IObtenerTodasRecetasPuertoDeEntrada, ObtenerTodasRecetasCasoDeUso>();
            services.AddScoped<IObtenerRecetaPorIdPuertoDeEntrada, ObtenerRecetaPorIdCasoDeUso>();
            services.AddScoped<ICrearRecetaPuertoDeEntrada, CrearRecetaCasoDeUso>();
            services.AddScoped<IActualizarRecetaPuertoDeEntrada, ActualizarRecetaCasoDeUso>();
            services.AddScoped<IEliminarRecetaPuertoDeEntrada, EliminarRecetaCasoDeUso>();

            // Ingrediente
            services.AddScoped<ICrearIngredientePuertoDeEntrada, CrearIngredienteCasoDeUso>();
            services.AddScoped<IActualizarIngredientePuertoDeEntrada, ActualizarIngredienteCasoDeUso>();
            services.AddScoped<IEliminarIngredientePuertoDeEntrada, EliminarIngredienteCasoDeUso>();

            // Venta
            services.AddScoped<IObtenerTodasVentasPuertoDeEntrada, ObtenerTodasVentasCasoDeUso>();
            services.AddScoped<IObtenerVentaPorIdPuertoDeEntrada, ObtenerVentaPorIdCasoDeUso>();
            services.AddScoped<ICrearVentaPuertoDeEntrada, CrearVentaCasoDeUso>();
            services.AddScoped<IEliminarVentaPuertoDeEntrada, EliminarVentaCasoDeUso>();
            services.AddScoped<IEditarVentaPuertoDeEntrada, EditarVentaCasoDeUso>();

            return services;
        }
    }
}