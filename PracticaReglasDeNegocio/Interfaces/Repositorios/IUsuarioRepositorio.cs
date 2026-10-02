using Practica.Entidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Repositorios
{
    public interface IUsuarioRepositorio : IUnidadDeTrabajo
    {
        Task<Usuarios> ObtenerUsuarioPorId(int idUsuario);
        Task<Usuarios> ObtenerUsuarioPorCorreo(string correo);
        Task<List<Usuarios>> ObtenerTodosUsuarios();
        Task CrearUsuario(Usuarios usuario);
        Task ActualizarUsuario(Usuarios usuario);
        Task BorrarUsuario(int idUsuario);
        Task<bool> ExisteCorreo(string correo);
        Task<bool> ExisteAdmin();
    }
}
