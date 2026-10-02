using Practica.Entidades.Entidades;

namespace PracticaReglasDeNegocio.Interfaces.Seguridad
{
    public interface IJwtServicio
    {
        string GenerarToken(Usuarios usuario);
    }
}