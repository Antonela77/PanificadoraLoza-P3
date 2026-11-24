using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using PracticaRepositorio.Contexto;
using PracticaRepositorio.Excepciones;

namespace PracticaRepositorio.Repositorios.VentaRepositorio
{
    public class VentaRepositorio : IVentaRepositorio
    {
        // DNI reservado para el cliente "Consumidor final"
        private const string DniConsumidorFinal = "00000000";

        private readonly PracticaContexto _contexto;

        public VentaRepositorio(PracticaContexto contexto)
        {
            _contexto = contexto;
        }

        public async Task<List<Venta>> ObtenerTodasVentas()
        {
            try
            {
                return await _contexto.Ventas
                    .Include(v => v.Cliente)
                    .Include(v => v.Usuario)
                    .Include(v => v.UsuarioEdicion)
                    .Include(v => v.Detalles.Where(d => !d.Borrado))
                        .ThenInclude(d => d.UnidadVenta)
                            .ThenInclude(u => u!.TipoProducto)
                    .Where(v => !v.Borrado)
                    .OrderByDescending(v => v.Fecha)
                    .ToListAsync();
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<Venta?> ObtenerVentaPorId(int idVenta)
        {
            try
            {
                return await _contexto.Ventas
                    .Include(v => v.Cliente)
                    .Include(v => v.Usuario)
                    .Include(v => v.UsuarioEdicion)
                    .Include(v => v.Detalles.Where(d => !d.Borrado))
                        .ThenInclude(d => d.UnidadVenta)
                            .ThenInclude(u => u!.TipoProducto)
                    .FirstOrDefaultAsync(v => v.Id == idVenta && !v.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task CrearVenta(Venta venta)
        {
            try
            {
                await _contexto.Ventas.AddAsync(venta);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<UnidadVenta?> ObtenerUnidadVentaPorId(int idUnidadVenta)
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

        public async Task<bool> ExisteCliente(int idCliente)
        {
            try
            {
                return await _contexto.Clientes.AnyAsync(c => c.Id == idCliente && !c.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<Cliente?> ObtenerClienteConsumidorFinal()
        {
            try
            {
                return await _contexto.Clientes
                    .FirstOrDefaultAsync(c => c.Dni == DniConsumidorFinal && !c.Borrado);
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
