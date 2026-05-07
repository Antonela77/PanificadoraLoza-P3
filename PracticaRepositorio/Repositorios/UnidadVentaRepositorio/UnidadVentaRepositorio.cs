using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using PracticaRepositorio.Contexto;
using PracticaRepositorio.Excepciones;

namespace PracticaRepositorio.Repositorios.UnidadVentaRepositorio
{
    public class UnidadVentaRepositorio : IUnidadVentaRepositorio
    {
        private readonly PracticaContexto _contexto;

        public UnidadVentaRepositorio(PracticaContexto contexto)
        {
            _contexto = contexto;
        }

        public async Task CrearUnidadVenta(UnidadVenta unidadVenta)
        {
            try
            {
                await _contexto.UnidadesVenta.AddAsync(unidadVenta);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        // trae todas las unidades de venta activas de un tipo de producto
        // Include carga el nombre del producto en la misma consulta
        public async Task<List<UnidadVenta>> ObtenerPorTipoProducto(int idTipoProducto)
        {
            try
            {
                return await _contexto.UnidadesVenta
                    .Include(u => u.TipoProducto)
                    .Where(u => u.IdTipoProducto == idTipoProducto && !u.Borrado)
                    .ToListAsync();
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<UnidadVenta?> ObtenerPorId(int idUnidadVenta)
        {
            try
            {
                return await _contexto.UnidadesVenta
                    .Include(u => u.TipoProducto)
                    .FirstOrDefaultAsync(u => u.Id == idUnidadVenta && !u.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task BorrarUnidadVenta(int idUnidadVenta)
        {
            try
            {
                var unidad = await _contexto.UnidadesVenta
                    .FirstOrDefaultAsync(u => u.Id == idUnidadVenta && !u.Borrado);

                if (unidad != null)
                {
                    unidad.Borrado = true;
                }
                else
                {
                    throw new DBMySqlException(404,
                        "Unidad de venta no encontrada o ya eliminada");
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