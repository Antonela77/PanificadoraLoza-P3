using Practica.Entidades.Entidades;

namespace PracticaReglasDeNegocio.Interfaces.Repositorios
{
    public interface IClienteRepositorio : IUnidadDeTrabajo
    {
        Task<Cliente> ObtenerClientePorId(int idCliente);
        Task CrearCliente(Cliente cliente); //esta el método que se usa para insertar un nuevo cliente,Cliente es el objeto que se va a insertar y cliente es el parámetro que se le pasa al método

        Task ActualizarCliente(Cliente cliente);
        Task BorrarCliente(int idCliente);
        Task<List<Cliente>> ObtenerTodosClientes();

    }
}

//establece que operaciones se pueden hacer con un cliente