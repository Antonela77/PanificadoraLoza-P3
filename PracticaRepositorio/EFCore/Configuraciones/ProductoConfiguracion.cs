using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

namespace PracticaRepositorio.EFCore.Configuraciones
{
    public class ProductoConfiguracion : IEntityTypeConfiguration<Producto>
    {
        public void Configure(EntityTypeBuilder<Producto> builder)
        {
            builder.ToTable("tipoproducto"); //nombre de la tabla en la base de datos

            builder.HasKey(t => t.Id); // Id viene de EntidadComun y mapea a idtipoprod que es el nombre en la base de datos

            builder.Property(t => t.Id)
                   .HasColumnName("idtipoproducto");

            builder.Property(t => t.Tipo)
                   .HasColumnName("tipoproducto")
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(t => t.Descripcion)
                   .HasColumnName("descripcion")
                   .HasMaxLength(500);

            // Configuración de las propiedades heredadas de EntidadComun
            builder.Property(t => t.CreadoPor).HasColumnName("CreadoPor");
            builder.Property(t => t.FechaCreado).HasColumnName("FechaCreado");
            builder.Property(t => t.ActualizadoPor).HasColumnName("ActualizadoPor");
            builder.Property(t => t.FechaActualizado).HasColumnName("FechaActualizado");
            builder.Property(t => t.Borrado).HasColumnName("Borrado");
        }
    }
}
