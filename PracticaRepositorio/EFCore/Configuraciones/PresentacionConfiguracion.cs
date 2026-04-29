using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

namespace PracticaRepositorio.EFCore.Configuraciones
{

    public class PresentacionConfiguracion : IEntityTypeConfiguration<PresentacionProducto>
    {
        public void Configure(EntityTypeBuilder<PresentacionProducto> builder)
        {
            // le dice a EF Core que esta entidad mapea a la tabla "productos"
            builder.ToTable("productos");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                   .HasColumnName("IdProducto");

            // FK al tipo de producto — columna "Producto" en la base
            builder.Property(p => p.IdTipoProducto)
                   .HasColumnName("Producto")
                   .IsRequired();

            // el enum se guarda como INT en la base
            builder.Property(p => p.Unidad)
                   .HasColumnName("Unidad")
                   .HasConversion<int>()
                   .IsRequired();

            builder.Property(p => p.Precio)
                   .HasColumnName("Precio")
                   .HasColumnType("decimal(10,2)")
                   .IsRequired();

            builder.Property(p => p.Borrado)
                   .HasColumnName("Borrado")
                   .HasDefaultValue(false);

            // relación: muchas presentaciones pertenecen a un tipo de producto
            builder.HasOne(p => p.TipoProducto)
                   .WithMany()
                   .HasForeignKey(p => p.IdTipoProducto);

            // campos heredados de EntidadComun
            // estos no existen en la tabla productos de MySQL,
            // así que los marcamos como ignorados
            builder.Ignore(p => p.CreadoPor);
            builder.Ignore(p => p.FechaCreado);
            builder.Ignore(p => p.ActualizadoPor);
            builder.Ignore(p => p.FechaActualizado);
        }
    }
}