using Practica.Entidades.Comun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica.Entidades.Entidades
{
    public class Usuarios : EntidadComun
    {
        public string NombreUsuario { get; set; }
        public string Correo { get; set; }
        public string Contraseña { get; set; }
        public int IdRol { get; set; }
        public Rol Rol { get; set; }
        public ICollection<Notas> Notas { get; set; }
    }
}
