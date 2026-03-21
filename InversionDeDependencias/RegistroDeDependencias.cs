using ClientePresentadores;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PracticaCasosDeUso;
using PracticaControladores;
using PracticaRepositorio;


namespace PracticaInversionDeDependencias
{
    // Clase estática que agrupa la configuración de servicios para la inyección de dependencias
    public static class RegistroDeDependencias
    {
        // Método de extensión para IServiceCollection que agrupa todos los servicios de la aplicación
        // Recibe la configuración, la cadena de conexión y devuelve la misma colección para encadenar
        public static IServiceCollection AddPracticaServices(this IServiceCollection services, IConfiguration configuration, string connectionStringName)
        {
            // Agrega los repositorios, casos de uso y presentadores a la colección de servicios
            services.AddServicesRepositorios(configuration, connectionStringName)

                .AddServicesCasosDeUso() // Agrega los casos de uso
                .AddServicesPresentador()
                .AddServicesControlador();


            // Devuelve la colección de servicios para permitir que se sigan encadenando configuraciones
            return services;
        }






    }

}//reunir todas las registraciones servicios en un solo lugar
