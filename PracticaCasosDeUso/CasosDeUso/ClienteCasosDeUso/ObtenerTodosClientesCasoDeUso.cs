using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.ClienteCasosDeUso
{
    // caso de uso que sirve para obtener todos los clientes desde la base de datos
    // implementa la interfaz que define lo que debe hacer este caso de uso
    public class ObtenerTodosClientesCasoDeUso : IObtenerTodosClientesPuertoDeEntrada
    {
        // declaro el repositorio que se va a usar para acceder a los clientes
        readonly IClienteRepositorio _obtenertodosclientesrepositorio;
        readonly IObtenerTodosClientesPuertoDeSalida _presentador;

        public ObtenerTodosClientesCasoDeUso(IClienteRepositorio obtenertodosclientesrepositorio, IObtenerTodosClientesPuertoDeSalida presentador)
        {
            _obtenertodosclientesrepositorio = obtenertodosclientesrepositorio;
            _presentador = presentador;
        }

        public async Task Manejar()
        {

            var respuesta = new ObtenerTodosClientesEnvoltorio();

            var clientesDTO = new List<ClienteRespuestaDTO>();

            // traigo todos los clientes desde el repositorio
            var clientes = await _obtenertodosclientesrepositorio.ObtenerTodosClientes();

            // verifico si no hay clientes y devuelve una lista vacía
            if (clientes == null || clientes.Count == 0)
            {

                respuesta.Clientes = clientesDTO;
                await _presentador.Manejar(respuesta);
                return;
            }

            
            foreach (var cliente in clientes)
            {
                var clienteRespuesta = new ClienteRespuestaDTO(
                    cliente.Id,
                    cliente.NombreCliente,
                    cliente.ApellidoCliente,
                    cliente.Dni,
                    cliente.Direccion,
                    cliente.Telefono,
                    cliente.Correo
                );

                clientesDTO.Add(clienteRespuesta);
            }

            // asigno la lista final de clientes transformados al envoltorio de respuesta
            respuesta.Clientes = clientesDTO;

            await _presentador.Manejar(respuesta);
        }
    }
}
