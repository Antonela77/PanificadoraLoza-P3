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
        private readonly PracticaContexto _contexto;  //declaro un campo privado para guardar el contexto de la base de datos

        public TipoProductoRepositorio(PracticaContexto contexto) // constructor que recibe el contexto para acceder a la base de datos
        {
            _contexto = contexto;
        }



        public async Task CrearTipoProducto(Producto tipoProducto)
        {
            try // intenta ejecutar el siguiente bloque de código
            {
                await _contexto.Productos.AddAsync(tipoProducto); //llama al método AddAsync del DbSet TipoProductos para agregar un nuevo tipo de producto a la base de datos y le manda los datos del tipo de producto, lo va a guardar en el contexto
            }
            catch (MySqlException ex) // captura cualquier excepción de MySQL que ocurra durante la operación
            {

                throw new DBMySqlException(ex.Number, ex.Message); // lanza una nueva excepción personalizada DBMySqlException con el número y mensaje de error original
            }

        }

        public async Task BorrarTipoProducto(int idTipo)
        {
            try
            {
                var tipoProducto = await _contexto.Productos.FirstOrDefaultAsync(t => t.Id == idTipo && !t.Borrado);


                if (tipoProducto != null)
                {
                    tipoProducto.Borrado = true; // marca como borrado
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

                return await _contexto.Productos.Where(t => !t.Borrado) //trae solo los que no están borrados
                    .ToListAsync();// convierte el resultado a una lista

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
    }
}
