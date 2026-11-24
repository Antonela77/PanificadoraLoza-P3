using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using PracticaRepositorio.Contexto;
using PracticaRepositorio.Excepciones;

namespace PracticaRepositorio.Repositorios.PedidoRepositorio
{
    public class PedidoRepositorio : IPedidoRepositorio
    {
        private readonly PracticaContexto _contexto;  //declaro un campo privado para guardar el contexto de la base de datos

        public PedidoRepositorio(PracticaContexto contexto) // constructor que recibe el contexto para acceder a la base de datos
        {
            _contexto = contexto;
        }



        public async Task CrearPedido(Pedido pedido)
        {
            try // intenta ejecutar el siguiente bloque de código
            {
                await _contexto.Pedidos.AddAsync(pedido); //llama al método AddAsync del DbSet Pedidos para agregar un nuevo pedido a la base de datos y le manda los datos del pedido, lo va a guardar en el contexto
            }
            catch (MySqlException ex) // captura cualquier excepción de MySQL que ocurra durante la operación
            {

                throw new DBMySqlException(ex.Number, ex.Message); // lanza una nueva excepción personalizada DBMySqlException con el número y mensaje de error original
            }

        }
        public async Task CrearDetallePedido(DetallePedido detallePedido)
        {
            try
            {
                await _contexto.DetallePedido.AddAsync(detallePedido);

            }
            catch (MySqlException ex)
            {

                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task BorrarPedido(int idPedido)
        {
            try
            {
                var pedido = await _contexto.Pedidos.FirstOrDefaultAsync(c => c.Id == idPedido && !c.Borrado);


                if (pedido != null)
                {
                    pedido.Borrado = true; // marca como borrado
                }
                else
                {
                    throw new DBMySqlException(404, "Pedido no encontrado, ha sido eliminado o no existe");
                }
            }

            catch (MySqlException ex)
            {

                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<List<Pedido>> ObtenerTodosPedidos()
        {
            try
            {

                return await _contexto.Pedidos
                    .Include(p => p.Cliente)

                    .Where(c => !c.Borrado) //trae solo los que no están borrados
                    .ToListAsync();// convierte el resultado a una lista

            }
            catch (MySqlException ex)
            {

                throw new DBMySqlException(ex.Number, ex.Message);
            }

        }
        public async Task<Pedido> ObtenerPedidoPorId(int idPedido)
        {
            try
            {

                return await _contexto.Pedidos
                    .Include(p => p.Cliente)        //carga el cliente asociado al pedido
                                                    //.Include(p => p.Producto)   //carga el tipo de producto asociado al pedido
                    .FirstOrDefaultAsync(c => c.Id == idPedido && !c.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }
        public async Task<Pedido> ObtenerDetallePedido(int idPedido)
        {
            try
            {
                // Usar 'Include' para cargar el Cliente
                return await _contexto.Pedidos
                .Include(p => p.Cliente)        // Necesario para NombreCliente, Direccion, Telefono

                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.UnidadVenta)
                // Filtramos por ID
                .FirstOrDefaultAsync(p => p.Id == idPedido);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public Task ActualizarPedido(Pedido pedido)
        {
            try
            {
                _contexto.Entry(pedido).State = EntityState.Modified;
                return Task.CompletedTask;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Error al actualizar pedido.", ex);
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

