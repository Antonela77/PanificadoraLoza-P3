using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

namespace PracticaRepositorio.EFCore.Configuraciones
{
    public class RecetaConfiguracion : IEntityTypeConfiguration<Receta>
    {
        public void Configure(EntityTypeBuilder<Receta> builder)
        {
            builder.ToTable("receta");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id)
                   .HasColumnName("idReceta");

            builder.Property(r => r.IdProducto)
                   .HasColumnName("producto")
                   .IsRequired();

            builder.Property(r => r.UnidadBase)
                   .HasColumnName("unidadBase")
                   .IsRequired()
                   .HasMaxLength(45);

            builder.Property(r => r.CantidadBase)
                   .HasColumnName("cantidadBase")
                   .HasColumnType("decimal(10,2)")
                   .IsRequired();

            builder.Property(r => r.PermiteDocena)
                   .HasColumnName("permiteDocena")
                   .IsRequired();

            builder.HasOne(r => r.Producto)
                   .WithMany()
                   .HasForeignKey(r => r.IdProducto);

            builder.HasMany(r => r.Ingredientes)
                   .WithOne(i => i.Receta)
                   .HasForeignKey(i => i.IdReceta);

            builder.Property(r => r.CreadoPor).HasColumnName("CreadoPor");
            builder.Property(r => r.FechaCreado).HasColumnName("FechaCreado");
            builder.Property(r => r.ActualizadoPor).HasColumnName("ActualizadoPor");
            builder.Property(r => r.FechaActualizado).HasColumnName("FechaActualizado");
            builder.Property(r => r.Borrado).HasColumnName("Borrado");
        }
    }
}