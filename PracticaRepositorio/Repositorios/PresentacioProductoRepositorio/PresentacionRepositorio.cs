using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using PracticaRepositorio.Contexto;
using PracticaRepositorio.Excepciones;

namespace PracticaRepositorio.Repositorios.PresentacionRepositorio
{
    public class PresentacionRepositorio : IPresentacionRepositorio
    {
        private readonly PracticaContexto _contexto;

        public PresentacionRepositorio(PracticaContexto contexto)
        {
            _contexto = contexto;
        }

        public async Task CrearPresentacion(PresentacionProducto presentacion)
        {
            try
            {
                await _contexto.Presentaciones.AddAsync(presentacion);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        // trae todas las presentaciones activas de un tipo de producto
        // Include carga los datos del TipoProducto en la misma consulta
        public async Task<List<PresentacionProducto>> ObtenerPorTipoProducto(int idTipoProducto)
        {
            try
            {
                return await _contexto.Presentaciones
                    .Include(p => p.TipoProducto)
                    .Where(p => p.IdTipoProducto == idTipoProducto && !p.Borrado)
                    .ToListAsync();
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<PresentacionProducto?> ObtenerPorId(int idPresentacion)
        {
            try
            {
                return await _contexto.Presentaciones
                    .Include(p => p.TipoProducto)
                    .FirstOrDefaultAsync(p => p.Id == idPresentacion && !p.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task BorrarPresentacion(int idPresentacion)
        {
            try
            {
                var presentacion = await _contexto.Presentaciones
                    .FirstOrDefaultAsync(p => p.Id == idPresentacion && !p.Borrado);

                if (presentacion != null)
                {
                    presentacion.Borrado = true;
                }
                else
                {
                    throw new DBMySqlException(404,
                        "Presentación no encontrada o ya eliminada");
                }
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task GuardarCambios()
        {
            try
            {
                await _contexto.SaveChangesAsync();
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}