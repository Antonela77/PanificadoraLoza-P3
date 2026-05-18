using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.UsuarioDTO
{
    public class ActualizarUsuarioSolicitudDTO
    {
        public ActualizarUsuarioSolicitudDTO(int idUsuario, string? nombreUsuario, string? correo, string? rol)
        {
            IdUsuario = idUsuario;
            NombreUsuario = nombreUsuario;
            Correo = correo;
            Rol = rol;
        }
        public int IdUsuario { get; }
        public string? NombreUsuario { get; }
        public string? Correo { get; }
        public string? Rol { get; }
    }
}

