using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.ClienteCasosDeUso
{
    public class EliminarClienteCasoDeUso : IEliminarClientePuertoDeEntrada
    {

        readonly IEliminarClientePuertoDeSalida _presentador;
        readonly IClienteRepositorio _eliminarclienterepositorio;

        public EliminarClienteCasoDeUso(IClienteRepositorio eliminarclienterepositorio, IEliminarClientePuertoDeSalida presentador)
        {
            _presentador = presentador; //inicializa _repositorio con el valor de repositorio
            _eliminarclienterepositorio = eliminarclienterepositorio;


        }
        public async Task Manejar(int idClienteAEliminar)
        {
            var clienteRespuesta = new BorrarClienteEnvoltorio();

            if (idClienteAEliminar <= 0)
            {
                clienteRespuesta.Mensaje = "Id de cliente inválido";
                await _presentador.Manejar(clienteRespuesta);
                return;

            }

            //busca el cliente por su id en la base de datos
            var cliente = await _eliminarclienterepositorio.ObtenerClientePorId(idClienteAEliminar); //llama al repositorio
            if (cliente == null) //si no existe devuelve null
            {
                clienteRespuesta.Mensaje = "Cliente no encontrado, o ya ha sido eliminado";
                await _presentador.Manejar(clienteRespuesta);
                return;
            }

            //si el cliente existe, procede a eliminarlo
            await _eliminarclienterepositorio.BorrarCliente(cliente.Id);
            await _eliminarclienterepositorio.GuardarCambios();


            clienteRespuesta.IdClienteEliminado = cliente.Id;
            clienteRespuesta.Mensaje = "Cliente eliminado correctamente";

            await _presentador.Manejar(clienteRespuesta); //llama al presentador para que maneje la respuesta
        }
    }
}
