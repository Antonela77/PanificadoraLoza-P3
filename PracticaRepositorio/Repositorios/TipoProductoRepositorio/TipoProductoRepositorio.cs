using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using PracticaRepositorio.Contexto;
using PracticaRepositorio.Excepciones;

namespace PracticaRepositorio.Repositorios.TipoProductoRepositorio
{
    public class TipoProductoRepositorio : ITipoProductoRepositorio
    {
        private readonly PracticaContexto _contexto;

        public TipoProductoRepositorio(PracticaContexto contexto)
        {
            _contexto = contexto;
        }

        public async Task CrearTipoProducto(Producto tipoProducto)
        {
            try
            {
                await _contexto.Productos.AddAsync(tipoProducto);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task BorrarTipoProducto(int idTipo)
        {
            try
            {
                var tipoProducto = await _contexto.Productos.FirstOrDefaultAsync(t => t.Id == idTipo && !t.Borrado);

                if (tipoProducto != null)
                {
                    tipoProducto.Borrado = true;
                }
                else
                {
                    throw new DBMySqlException(404, "Tipo de producto no encontrado, ha sido eliminado o no existe");
                }
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<List<Producto>> ObtenerTodosTipoProducto()
        {
            try
            {
                return await _contexto.Productos
                    .Where(t => !t.Borrado)
                    .ToListAsync();
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<Producto> ObtenerTipoProductoPorId(int idTipoProducto)
        {
            try
            {
                return await _contexto.Productos.FirstOrDefaultAsync(t => t.Id == idTipoProducto && !t.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public Task ActualizarTipoProducto(Producto tipoProducto)
        {
            try
            {
                _contexto.Entry(tipoProducto).State = EntityState.Modified;
                return Task.CompletedTask;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Error al actualizar tipo de producto.", ex);
            }
        }

        public async Task GuardarCambios()
        {
            await _contexto.SaveChangesAsync();
        }

        // NUEVO: cuenta las unidades de venta activas de un tipo de producto
        public async Task<int> ContarUnidadesVentaPorTipoProducto(int idTipoProducto)
        {
            try
            {
                return await _contexto.UnidadesVenta
                    .CountAsync(u => u.IdTipoProducto == idTipoProducto && !u.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }
    }
}