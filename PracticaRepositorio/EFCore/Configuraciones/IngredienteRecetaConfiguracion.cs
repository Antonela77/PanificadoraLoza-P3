using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

namespace PracticaRepositorio.EFCore.Configuraciones
{
    public class IngredienteRecetaConfiguracion : IEntityTypeConfiguration<IngredienteReceta>
    {
        public void Configure(EntityTypeBuilder<IngredienteReceta> builder)
        {
            builder.ToTable("ingredientereceta");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.Id)
                   .HasColumnName("idIngrediente");

            builder.Property(i => i.IdReceta)
                   .HasColumnName("receta")
                   .IsRequired();

            builder.Property(i => i.Nombre)
                   .HasColumnName("nombre")
                   .IsRequired()
                   .HasMaxLength(45);

            builder.Property(i => i.Cantidad)
                   .HasColumnName("cantidad")
                   .HasColumnType("decimal(10,0)")
                   .IsRequired();

            builder.Property(i => i.Unidad)
                   .HasColumnName("unidad")
                   .IsRequired()
                   .HasMaxLength(45);

            builder.HasOne(i => i.Receta)
                   .WithMany(r => r.Ingredientes)
                   .HasForeignKey(i => i.IdReceta);

            builder.Property(i => i.CreadoPor).HasColumnName("CreadoPor");
            builder.Property(i => i.FechaCreado).HasColumnName("FechaCreado");
            builder.Property(i => i.ActualizadoPor).HasColumnName("ActualizadoPor");
            builder.Property(i => i.FechaActualizado).HasColumnName("FechaActualizado");
            builder.Property(i => i.Borrado).HasColumnName("Borrado");
        }
    }
}