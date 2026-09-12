using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

namespace PracticaRepositorio.EFCore.Configuraciones
{
    public class NotasConfiguracion : IEntityTypeConfiguration<Notas>
    {
        public void Configure(EntityTypeBuilder<Notas> builder)
        {
            builder.ToTable("notas");
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Id).HasColumnName("idnotas");
            builder.Property(n => n.Nota).HasColumnName("nota").HasMaxLength(255);
            builder.Property(n => n.UsuarioId).HasColumnName("usuario").IsRequired();
            builder.Property(n => n.CreadoPor).HasColumnName("CreadoPor");
            builder.Property(n => n.FechaCreado).HasColumnName("FechaCreado");
            builder.Property(n => n.ActualizadoPor).HasColumnName("ActualizadoPor");
            builder.Property(n => n.FechaActualizado).HasColumnName("FechaActualizado");
            builder.Property(n => n.Borrado).HasColumnName("Borrado");
        }
    }
}