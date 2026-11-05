using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Practica.Entidades.Enums;
using PracticaReglasDeNegocio.DTOs.ReporteDTOs;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using PracticaRepositorio.Contexto;
using PracticaRepositorio.Excepciones;

namespace PracticaRepositorio.Repositorios.ReporteRepositorio
{
    public class ReporteRepositorio : IReporteRepositorio
    {
        private readonly PracticaContexto _contexto;

        public ReporteRepositorio(PracticaContexto contexto)
        {
            _contexto = contexto;
        }

        public async Task<int> ObtenerPedidosHoy()
        {
            try
            {
                var hoy = DateTime.Today;
                var manana = hoy.AddDays(1);
                return await _contexto.Pedidos
                    .Where(p => !p.Borrado && p.FechaPedido >= hoy && p.FechaPedido < manana)
                    .CountAsync();
            }
            catch (MySqlException ex) { throw new DBMySqlException(ex.Number, ex.Message); }
        }

        public async Task<int> ObtenerPedidosPendientes()
        {
            try
            {
                return await _contexto.Pedidos
                    .Where(p => !p.Borrado && p.Estado == EstadoPedido.Pendiente)
                    .CountAsync();
            }
            catch (MySqlException ex) { throw new DBMySqlException(ex.Number, ex.Message); }
        }

        public async Task<int> ObtenerEntregadosHoy()
        {
            try
            {
                var hoy = DateTime.Today;
                var manana = hoy.AddDays(1);
                return await _contexto.Pedidos
                    .Where(p => !p.Borrado && p.Estado == EstadoPedido.Entregado
                           && p.FechaActualizado >= hoy && p.FechaActualizado < manana)
                    .CountAsync();
            }
            catch (MySqlException ex) { throw new DBMySqlException(ex.Number, ex.Message); }
        }

        public async Task<int> ObtenerClientesRegistrados()
        {
            try
            {
                return await _contexto.Clientes
                    .Where(c => !c.Borrado)
                    .CountAsync();
            }
            catch (MySqlException ex) { throw new DBMySqlException(ex.Number, ex.Message); }
        }

        public async Task<List<PedidosPorDiaDTO>> ObtenerPedidosUltimos7Dias()
        {
            try
            {
                var hoy = DateTime.Today;
                var hace7Dias = hoy.AddDays(-6);

                // Traé los pedidos de los últimos 7 días
                var pedidos = await _contexto.Pedidos
                    .Where(p => !p.Borrado && p.FechaPedido >= hace7Dias && p.FechaPedido < hoy.AddDays(1))
                    .ToListAsync();

                // Generá los 7 días completos incluyendo los que no tienen pedidos
                var resultado = new List<PedidosPorDiaDTO>();
                for (int i = 0; i < 7; i++)
                {
                    var dia = hace7Dias.AddDays(i);
                    var cantidad = pedidos.Count(p => p.FechaPedido.Date == dia.Date);
                    resultado.Add(new PedidosPorDiaDTO
                    {
                        Dia = dia.ToString("ddd", new System.Globalization.CultureInfo("es-AR")),
                        Fecha = dia.ToString("dd/MM"),
                        Cantidad = cantidad
                    });
                }
                return resultado;
            }
            catch (MySqlException ex) { throw new DBMySqlException(ex.Number, ex.Message); }
        }

        public async Task<List<ProductoMasPedidoDTO>> ObtenerTop5Productos()
        {
            try
            {
                var hace7Dias = DateTime.Today.AddDays(-6);

                var top5 = await _contexto.DetallePedido
                    .Include(d => d.Pedido)
                    .Include(d => d.Producto)
                    .Where(d => !d.Borrado
                           && d.Pedido != null
                           && !d.Pedido.Borrado
                           && d.Pedido.Estado != EstadoPedido.Cancelado
                           && d.Pedido.FechaPedido >= hace7Dias)
                    .GroupBy(d => new { d.IdProducto, d.Producto.Tipo })
                    .Select(g => new
                    {
                        IdProducto = g.Key.IdProducto,
                        NombreProducto = g.Key.Tipo,
                        TotalUnidades = g.Sum(d => d.Cantidad)
                    })
                    .OrderByDescending(x => x.TotalUnidades)
                    .ThenBy(x => x.IdProducto)
                    .Take(5)
                    .ToListAsync();

                return top5.Select((p, index) => new ProductoMasPedidoDTO
                {
                    Posicion = index + 1,
                    NombreProducto = p.NombreProducto,
                    TotalUnidades = p.TotalUnidades
                }).ToList();
            }
            catch (MySqlException ex) { throw new DBMySqlException(ex.Number, ex.Message); }
        }

        public async Task<List<UltimoPedidoDTO>> ObtenerUltimosPedidos()
        {
            try
            {
                return await _contexto.Pedidos
                    .Include(p => p.Cliente)
                    .Where(p => !p.Borrado)
                    .OrderByDescending(p => p.FechaPedido)
                    .Take(5)
                    .Select(p => new UltimoPedidoDTO
                    {
                        IdPedido = p.Id,
                        NombreCliente = p.Cliente != null ? p.Cliente.NombreCliente : "Sin cliente",
                        FechaPedido = p.FechaPedido,
                        Estado = p.Estado.ToString()
                    })
                    .ToListAsync();
            }
            catch (MySqlException ex) { throw new DBMySqlException(ex.Number, ex.Message); }
        }
        public async Task<ResumenVentasMesDTO> ObtenerResumenVentasMes()
        {
            try
            {
                var hoy = DateTime.Today;
                var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
                var inicioMesSiguiente = inicioMes.AddMonths(1);

                var totales = await _contexto.Ventas
                    .Where(v => !v.Borrado
                           && v.Estado != EstadoVenta.Anulada
                           && v.Fecha >= inicioMes
                           && v.Fecha < inicioMesSiguiente)
                    .Select(v => v.Detalles
                        .Where(d => !d.Borrado)
                        .Sum(d => d.Cantidad * d.Precio))
                    .ToListAsync();

                var cantidad = totales.Count;
                var facturacion = totales.Sum();

                return new ResumenVentasMesDTO
                {
                    Facturacion = facturacion,
                    CantidadVentas = cantidad,
                    PromedioPorOperacion = cantidad > 0 ? facturacion / cantidad : 0
                };
            }
            catch (MySqlException ex) { throw new DBMySqlException(ex.Number, ex.Message); }
        }
    }
}