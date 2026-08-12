using Practica.Entidades.Comun;

namespace Practica.Entidades.Entidades
{
    public class Rol : EntidadComun
    {
        public string Nombre { get; set; }
        public ICollection<Usuarios> Usuarios { get; set; }
    }
}