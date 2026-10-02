using Practica.Entidades.Comun;

namespace Practica.Entidades.Entidades
{
    public class Notas : EntidadComun
    {
        public string Nota { get; set; }
        public int UsuarioId { get; set; } // FK a usuario
        public Usuarios UsuarioNavegacion { get; set; } // navegación (entidad)
        // navegación: cada nota pertenece a un usuario
       
    }
}
