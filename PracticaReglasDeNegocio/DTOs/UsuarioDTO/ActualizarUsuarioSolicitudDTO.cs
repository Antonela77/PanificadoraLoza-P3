using Practica.Entidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.UsuarioDTO
{
    public class ActualizarUsuarioSolicitudDTO
    {
        public ActualizarUsuarioSolicitudDTO(int idUsuario, string? nombreUsuario, string? correo,
            string? contraseña, int? idRol, int idAdmin, string? contraseñaAdmin)
        {
            IdUsuario = idUsuario;
            NombreUsuario = nombreUsuario;
            Correo = correo;
            Contraseña = contraseña;
            IdRol = idRol;
            IdAdmin = idAdmin;
            ContraseñaAdmin = contraseñaAdmin;
        }
        public int IdUsuario { get; }
        public string? NombreUsuario { get; }
        public string? Correo { get; }
        public string? Contraseña { get; }
        public int? IdRol { get; }
        public int IdAdmin { get; }
        public string? ContraseñaAdmin { get; }
    }
}

