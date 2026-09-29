using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.ClienteCasosDeUso
{
    public class ObtenerClientePorIdCasoDeUso : IObtenerClientePorIdPuertoDeEntrada
    {
        readonly IObtenerClientePorIdPuertoDeSalida _presentador;
        readonly IClienteRepositorio _obtenerporidrepositorio;

        public ObtenerClientePorIdCasoDeUso(IClienteRepositorio obtenerporidrepositorio, IObtenerClientePorIdPuertoDeSalida presentador)
        {
            _presentador = presentador;
            _obtenerporidrepositorio = obtenerporidrepositorio;
        }
        public async Task Manejar(int idClientePorId)
        {

            var clienteRespuesta = new ObtenerClientePorIdEnvoltorio(); //crea un objeto que va a contener la respuesta

            var cliente = await _obtenerporidrepositorio.ObtenerClientePorId(idClientePorId); //llama al repositorio 


            if (cliente == null)
            {
                clienteRespuesta.ErroresValidacion.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdCliente",
                    ErrorMessage = "El cliente ingresado no existe o fue eliminado"

                });

                await _presentador.Manejar(clienteRespuesta);
                return;
            }
           
            clienteRespuesta.Cliente = new ClienteRespuestaDTO(
                cliente.Id,
                cliente.NombreCliente,
                cliente.ApellidoCliente,
                cliente.Dni,
                cliente.Direccion, 
                cliente.Telefono,
                cliente.Correo
);

            await _presentador.Manejar(clienteRespuesta); //llama al presentador para que maneje la respuesta, en este caso muestra los datos del cliente obtenido
        }
    }
}
