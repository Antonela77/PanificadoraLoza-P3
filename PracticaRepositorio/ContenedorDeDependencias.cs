using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using PracticaReglasDeNegocio.Interfaces.Seguridad;
using PracticaRepositorio.Contexto;
using PracticaRepositorio.Repositorios.ClienteRepositorio;
using PracticaRepositorio.Repositorios.PedidoRepositorio;
using PracticaRepositorio.Repositorios.ReporteRepositorio;
using PracticaRepositorio.Repositorios.TipoProductoRepositorio;
using PracticaRepositorio.Repositorios.UnidadVentaRepositorio;
using PracticaRepositorio.Repositorios.UsuarioRepositorio;
using PracticaRepositorio.Repositorios.RecetaRepositorio;
using PracticaRepositorio.Repositorios.VentaRepositorio;
using PracticaRepositorio.Seguridad;

namespace PracticaRepositorio
{
    public static class ContenedorDeDependencias
    {
        public static IServiceCollection AddServicesRepositorios(this IServiceCollection services,
            IConfiguration configuration, string connectionStringName)
        // Este método extiende IServiceCollection para registrar los servicios y repositorios de la aplicación.
        {
            services.AddDbContext<PracticaContexto>(options =>
                options.UseMySql(configuration.GetConnectionString(connectionStringName),
                ServerVersion.AutoDetect(configuration.GetConnectionString(connectionStringName))
                ));// Registra el contexto de la base de datos PracticaContexto con MySQL usando la cadena de conexión especificada.

            services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
            services.AddScoped<ITipoProductoRepositorio, TipoProductoRepositorio>();
            services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();
            services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
            services.AddScoped<IJwtServicio, JwtServicio>();
            services.AddScoped<IUnidadVentaRepositorio, UnidadVentaRepositorio>();
            services.AddScoped<IReporteRepositorio, ReporteRepositorio>();

            services.AddScoped<IRecetaRepositorio, RecetaRepositorio>();
            services.AddScoped<IVentaRepositorio, VentaRepositorio>();
            return services;

        }
    }


}
//el contenedor de dependencias es una clase estática que contiene un método para registrar servicios y repositorios
//en el contenedor de inyección de dependencias de ASP.NET Core.