using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using PracticaRepositorio.Contexto;
using PracticaRepositorio.Excepciones;

namespace PracticaRepositorio.Repositorios.RecetaRepositorio
{
    public class RecetaRepositorio : IRecetaRepositorio
    {
        private readonly PracticaContexto _contexto;

        public RecetaRepositorio(PracticaContexto contexto)
        {
            _contexto = contexto;
        }

        public async Task<List<Receta>> ObtenerTodasRecetas()
        {
            try
            {
                return await _contexto.Recetas
                    .Include(r => r.Producto)
                    .Include(r => r.Ingredientes.Where(i => !i.Borrado))
                    .Where(r => !r.Borrado)
                    .ToListAsync();
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<Receta?> ObtenerRecetaPorId(int idReceta)
        {
            try
            {
                return await _contexto.Recetas
                    .Include(r => r.Producto)
                    .Include(r => r.Ingredientes.Where(i => !i.Borrado))
                    .FirstOrDefaultAsync(r => r.Id == idReceta && !r.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<Receta?> ObtenerRecetaPorProducto(int idProducto)
        {
            try
            {
                return await _contexto.Recetas
                    .Include(r => r.Producto)
                    .Include(r => r.Ingredientes.Where(i => !i.Borrado))
                    .FirstOrDefaultAsync(r => r.IdProducto == idProducto && !r.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task CrearReceta(Receta receta)
        {
            try
            {
                await _contexto.Recetas.AddAsync(receta);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public Task ActualizarReceta(Receta receta)
        {
            try
            {
                _contexto.Entry(receta).State = EntityState.Modified;
                return Task.CompletedTask;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Error al actualizar receta.", ex);
            }
        }

        public async Task BorrarReceta(int idReceta)
        {
            try
            {
                var receta = await _contexto.Recetas.FirstOrDefaultAsync(r => r.Id == idReceta && !r.Borrado);
                if (receta != null)
                {
                    receta.Borrado = true;
                }
                else
                {
                    throw new DBMySqlException(404, "Receta no encontrada o ya eliminada.");
                }
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        // ── Ingredientes ──

        public async Task CrearIngrediente(IngredienteReceta ingrediente)
        {
            try
            {
                await _contexto.IngredientesReceta.AddAsync(ingrediente);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<IngredienteReceta?> ObtenerIngredientePorId(int idIngrediente)
        {
            try
            {
                return await _contexto.IngredientesReceta
                    .FirstOrDefaultAsync(i => i.Id == idIngrediente && !i.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public Task ActualizarIngrediente(IngredienteReceta ingrediente)
        {
            try
            {
                _contexto.Entry(ingrediente).State = EntityState.Modified;
                return Task.CompletedTask;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Error al actualizar ingrediente.", ex);
            }
        }

        public async Task BorrarIngrediente(int idIngrediente)
        {
            try
            {
                var ingrediente = await _contexto.IngredientesReceta
                    .FirstOrDefaultAsync(i => i.Id == idIngrediente && !i.Borrado);
                if (ingrediente != null)
                {
                    ingrediente.Borrado = true;
                }
                else
                {
                    throw new DBMySqlException(404, "Ingrediente no encontrado o ya eliminado.");
                }
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<List<IngredienteReceta>> ObtenerIngredientesPorReceta(int idReceta)
        {
            try
            {
                return await _contexto.IngredientesReceta
                    .Where(i => i.IdReceta == idReceta && !i.Borrado)
                    .ToListAsync();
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