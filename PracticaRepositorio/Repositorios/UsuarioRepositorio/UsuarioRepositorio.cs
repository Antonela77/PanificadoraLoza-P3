using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using PracticaRepositorio.Contexto;
using PracticaRepositorio.Excepciones;

namespace PracticaRepositorio.Repositorios.UsuarioRepositorio
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly PracticaContexto _contexto;

        public UsuarioRepositorio(PracticaContexto contexto)
        {
            _contexto = contexto;
        }

        public async Task CrearUsuario(Usuarios usuario)
        {
            try
            {
                await _contexto.Usuarios.AddAsync(usuario);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<Usuarios> ObtenerUsuarioPorId(int idUsuario)
        {
            try
            {
                return await _contexto.Usuarios
                    .Include(u => u.Rol)
                    .FirstOrDefaultAsync(u => u.Id == idUsuario && !u.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<Usuarios> ObtenerUsuarioPorCorreo(string correo)
        {
            try
            {
                return await _contexto.Usuarios
                    .Include(u => u.Rol)
                    .FirstOrDefaultAsync(u => u.Correo == correo && !u.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<List<Usuarios>> ObtenerTodosUsuarios()
        {
            try
            {
                return await _contexto.Usuarios
                    .Include(u => u.Rol)
                    .Where(u => !u.Borrado)
                    .ToListAsync();
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task ActualizarUsuario(Usuarios usuario)
        {
            try
            {
                _contexto.Entry(usuario).State = EntityState.Modified;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Error al actualizar usuario.", ex);
            }
        }

        public async Task BorrarUsuario(int idUsuario)
        {
            try
            {
                var usuario = await _contexto.Usuarios.FirstOrDefaultAsync(u => u.Id == idUsuario && !u.Borrado);
                if (usuario != null)
                    usuario.Borrado = true;
                else
                    throw new DBMySqlException(404, "Usuario no encontrado o ya eliminado");
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<bool> ExisteCorreo(string correo)
        {
            try
            {
                return await _contexto.Usuarios.AnyAsync(u => u.Correo == correo && !u.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }
        public async Task<bool> ExisteAdmin()
        {
            try
            {
                return await _contexto.Usuarios.AnyAsync(u => u.IdRol == 1 && !u.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }
        public async Task GuardarCambios()
        {
            await _contexto.SaveChangesAsync();
        }
    }
}