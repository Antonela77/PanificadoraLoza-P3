
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.Interfaces.Repositorios;
using PracticaRepositorio.Contexto;
using PracticaRepositorio.Excepciones;

namespace PracticaRepositorio.Repositorios.ClienteRepositorio
{
    public class ClienteRepositorio : IClienteRepositorio
    {
        private readonly PracticaContexto _contexto;  //declaro un campo privado para guardar el contexto de la base de datos

        public ClienteRepositorio(PracticaContexto contexto) // constructor que recibe el contexto para acceder a la base de datos
        {
            _contexto = contexto;
        }



        public async Task CrearCliente(Cliente cliente)
        {
            try // intenta ejecutar el siguiente bloque de código
            {
                await _contexto.Clientes.AddAsync(cliente); //llama al método AddAsync del DbSet Clientes para agregar un nuevo cliente a la base de datos y le manda los datos del cliente, lo va a guardar en el contexto
            }
            catch (MySqlException ex) // captura cualquier excepción de MySQL que ocurra durante la operación
            {

                throw new DBMySqlException(ex.Number, ex.Message); // lanza una nueva excepción personalizada DBMySqlException con el número y mensaje de error original
            }

        }

        public async Task BorrarCliente(int idCliente)
        {
            try
            {
                var cliente = await _contexto.Clientes.FirstOrDefaultAsync(c => c.Id == idCliente && !c.Borrado);


                if (cliente != null)
                {
                    cliente.Borrado = true; // marca como borrado
                }
                else
                {
                    throw new DBMySqlException(404, "Cliente no encontrado, ha sido eliminado o no existe");
                }
            }

            catch (MySqlException ex)
            {

                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task<List<Cliente>> ObtenerTodosClientes()
        {
            try
            {

                return await _contexto.Clientes.Where(c => !c.Borrado) //trae solo los que no están borrados
                    .ToListAsync();// convierte el resultado a una lista

            }
            catch (MySqlException ex)
            {

                throw new DBMySqlException(ex.Number, ex.Message);
            }

        }
        public async Task<List<Cliente>> ObtenerClientesBorrados()
        {
            try
            {
                return await _contexto.Clientes
                    .Where(c => c.Borrado)   // solo los eliminados
                    .ToListAsync();
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }
        public async Task<Cliente> ObtenerClientePorId(int idCliente)
        {
            try
            {

                return await _contexto.Clientes.FirstOrDefaultAsync(c => c.Id == idCliente && !c.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }


        public Task ActualizarCliente(Cliente cliente)
        {
            try
            {
                _contexto.Entry(cliente).State = EntityState.Modified;
                return Task.CompletedTask;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Error al actualizar cliente.", ex);
            }
        }


        public async Task GuardarCambios()
        {
            await _contexto.SaveChangesAsync();
        }
        public async Task<Cliente?> ObtenerClienteBorradoPorDni(string dni)
        {
            try
            {
                return await _contexto.Clientes
                    .FirstOrDefaultAsync(c => c.Dni == dni && c.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }

        public async Task RestaurarCliente(int idCliente)
        {
            try
            {
                var cliente = await _contexto.Clientes
                    .FirstOrDefaultAsync(c => c.Id == idCliente && c.Borrado);

                if (cliente != null)
                    cliente.Borrado = false;
                else
                    throw new DBMySqlException(404, "Cliente no encontrado o no está eliminado");
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }
        public async Task<Cliente?> ObtenerClienteBorradoPorId(int idCliente)
        {
            try
            {
                return await _contexto.Clientes
                    .FirstOrDefaultAsync(c => c.Id == idCliente && c.Borrado);
            }
            catch (MySqlException ex)
            {
                throw new DBMySqlException(ex.Number, ex.Message);
            }
        }
    }
}
