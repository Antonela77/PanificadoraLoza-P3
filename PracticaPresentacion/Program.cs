using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PracticaInversionDeDependencias;
using PracticaPresentacion.Formularios;
using System;
using System.Windows.Forms;

namespace PracticaPresentacion
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // ?? Cargar configuración desde appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // ?? Crear contenedor de servicios
            var services = new ServiceCollection();

            // ?? Registrar dependencias (repos, casos de uso, presentadores)
            services.AddPracticaServices(configuration, "MiConexion");

            // ?? Registrar el formulario principal
            services.AddScoped<FormCliente>();

            // ?? Construir el proveedor
            var provider = services.BuildServiceProvider();

            // ?? Ejecutar la app con el formulario inyectado
            Application.Run(provider.GetRequiredService<FormCliente>());
        }
    }
}
