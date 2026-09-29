using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

//clase que configura la entidad Cliente para que el contexto sepa cómo mapearla a la base de datos

namespace PracticaRepositorio.EFCore.Configuraciones
{
    public class ClienteConfiguracion : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("cliente"); //nombre de la tabla en la base de datos

            builder.HasKey(c => c.Id); // Id viene de EntidadComun y mapea a idclientes que es el nombre en la base de datos

            builder.Property(c => c.Id) 
                   .HasColumnName("idclientes");

            builder.Property(c => c.NombreCliente)
                   .HasColumnName("nombre")
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(c => c.ApellidoCliente)
                   .HasColumnName("apellido")
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Dni)
                   .HasColumnName("dni")
                   .IsRequired();

            builder.Property(c => c.Direccion)
                   .HasColumnName("direccion")
                   .HasMaxLength(150);

            builder.Property(c => c.Telefono)
                   .HasColumnName("telefono")
                   .HasMaxLength(30);

            builder.Property(c => c.Correo)
                   .HasColumnName("correo")
                   .HasMaxLength(100);

            // Configuración de las propiedades heredadas de EntidadComun
            builder.Property(c => c.CreadoPor).HasColumnName("CreadoPor");
            builder.Property(c => c.FechaCreado).HasColumnName("FechaCreado");
            builder.Property(c => c.ActualizadoPor).HasColumnName("ActualizadoPor");
            builder.Property(c => c.FechaActualizado).HasColumnName("FechaActualizado");
            builder.Property(c => c.Borrado).HasColumnName("Borrado");
        }
    }
}
