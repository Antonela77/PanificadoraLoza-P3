using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.ClienteCasosDeUso
{
    public class ObtenerTodosClientesCasoDeUso : IObtenerTodosClientesPuertoDeEntrada
    {
        readonly IClienteRepositorio _obtenertodosclientesrepositorio;
        readonly IObtenerTodosClientesPuertoDeSalida _presentador;

        public ObtenerTodosClientesCasoDeUso(IClienteRepositorio obtenertodosclientesrepositorio, IObtenerTodosClientesPuertoDeSalida presentador)
        {
            _obtenertodosclientesrepositorio = obtenertodosclientesrepositorio;
            _presentador = presentador;
        }

        // CAMBIO 1: ahora recibe el parámetro soloEliminados
        public async Task Manejar(bool soloEliminados = false)
        {
            var respuesta = new ObtenerTodosClientesEnvoltorio();

            var clientesDTO = new List<ClienteRespuestaDTO>();

            // CAMBIO 2: según el parámetro trae los eliminados o los activos
            var clientes = soloEliminados
                ? await _obtenertodosclientesrepositorio.ObtenerClientesBorrados()
                : await _obtenertodosclientesrepositorio.ObtenerTodosClientes();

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

            respuesta.Clientes = clientesDTO;

            await _presentador.Manejar(respuesta);
        }
    }
}