using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

namespace PracticaRepositorio.EFCore.Configuraciones
{
    public class RolConfiguracion : IEntityTypeConfiguration<Rol>
    {
        public void Configure(EntityTypeBuilder<Rol> builder)
        {
            builder.ToTable("rol");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id).HasColumnName("idrol");
            builder.Property(r => r.Nombre).HasColumnName("nombre").IsRequired().HasMaxLength(45);
            builder.Property(r => r.CreadoPor).HasColumnName("CreadoPor");
            builder.Property(r => r.FechaCreado).HasColumnName("FechaCreado");
            builder.Property(r => r.ActualizadoPor).HasColumnName("ActualizadoPor");
            builder.Property(r => r.FechaActualizado).HasColumnName("FechaActualizado");
            builder.Property(r => r.Borrado).HasColumnName("Borrado");
        }
    }
}