using Practica.Entidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.DTOs.UsuarioDTO
{
    public class UsuarioRespuestaDTO
    {
        public UsuarioRespuestaDTO(int idUsuario, string nombreUsuario, string correo, int idRol, string nombreRol)
        {
            IdUsuario = idUsuario;
            NombreUsuario = nombreUsuario;
            Correo = correo;
            IdRol = idRol;
            NombreRol = nombreRol;

        }
        public int IdUsuario { get; }
        public string NombreUsuario { get; }
        public string Correo { get; }
        public int IdRol { get; }
        public string NombreRol { get; }

    }
}
