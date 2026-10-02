using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practica.Entidades.Entidades;

namespace PracticaRepositorio.EFCore.Configuraciones
{
    public class UsuarioConfiguracion : IEntityTypeConfiguration<Usuarios>
    {
        public void Configure(EntityTypeBuilder<Usuarios> builder)
        {
            builder.ToTable("usuario");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id).HasColumnName("idusuario");
            builder.Property(u => u.NombreUsuario).HasColumnName("nombreusuario").HasMaxLength(45);
            builder.Property(u => u.Correo).HasColumnName("correo").HasMaxLength(45);
            builder.Property(u => u.Contraseña).HasColumnName("contraseña").HasMaxLength(255);
            builder.Property(u => u.IdRol).HasColumnName("idrol").IsRequired();
            builder.Property(u => u.CreadoPor).HasColumnName("CreadoPor");
            builder.Property(u => u.FechaCreado).HasColumnName("FechaCreado");
            builder.Property(u => u.ActualizadoPor).HasColumnName("ActualizadoPor");
            builder.Property(u => u.FechaActualizado).HasColumnName("FechaActualizado");
            builder.Property(u => u.Borrado).HasColumnName("Borrado");

            builder.HasOne(u => u.Rol)
                   .WithMany(r => r.Usuarios)
                   .HasForeignKey(u => u.IdRol);

            builder.HasMany(u => u.Notas)
                   .WithOne(n => n.UsuarioNavegacion)
                   .HasForeignKey(n => n.UsuarioId);
        }
    }
}