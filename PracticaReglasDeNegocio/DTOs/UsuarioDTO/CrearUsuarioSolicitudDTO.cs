using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.UsuarioDTO
{
    public class CrearUsuarioSolicitudDTO
    {
        public string NombreUsuario { get; set; }
        public string Correo { get; set; }
        public string Contraseña { get; set; }
        public int IdRol { get; set; }
    }
}
