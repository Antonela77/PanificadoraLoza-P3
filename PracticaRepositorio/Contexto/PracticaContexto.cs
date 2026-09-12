using Microsoft.EntityFrameworkCore;
using Practica.Entidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PracticaRepositorio.Contexto
{
    public class PracticaContexto : DbContext //clase base para interactuar con la base de datos en EFC
    {
        public PracticaContexto(DbContextOptions<PracticaContexto> options) : base(options) //DbContextOptions permite configurar el contexto de la base de datos, options es un objeto que contiene las opciones de configuración para el contexto de la base de datos :base (options) es una llamada al constructor de la clase base DbContext con las opciones proporcionadas
        {
            // Constructor que recibe las opciones de configuración para el contexto de la base de datos
        }

        public DbSet<Cliente> Clientes { get; set; }
        //representa la tabla Clientes en la base de datos y permite realizar operaciones CRUD sobre ella.

        public DbSet<Producto> Productos { get; set; }
        //representa la tabla TipoProductos en la base de datos y permite realizar operaciones CRUD sobre ella.
        //método para configurar el modelo de base de datos
        public DbSet<DetallePedido> DetallePedido { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        //public object Usuarios { get; internal set; }

        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Notas> Notas { get; set; }
        public DbSet<Rol> Roles { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aplica configuraciones de entidades desde el ensamblado actual.
            modelBuilder.ApplyConfigurationsFromAssembly 
                (Assembly.GetExecutingAssembly());

        }
    }
}
