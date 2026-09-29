// PracticaCasosDeUso/CasosDeUso/ClienteCasosDeUso/RestaurarClienteCasoDeUso.cs
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.ClienteCasosDeUso
{
    public class RestaurarClienteCasoDeUso : IRestaurarClientePuertoDeEntrada
    {
        readonly IClienteRepositorio _repositorio;
        readonly IRestaurarClientePuertoDeSalida _presentador;

        public RestaurarClienteCasoDeUso(IClienteRepositorio repositorio, IRestaurarClientePuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(int idCliente)
        {
            var respuesta = new RestaurarClienteEnvoltorio();

            if (idCliente <= 0)
            {
                respuesta.Mensaje = "Id de cliente inválido";
                await _presentador.Manejar(respuesta);
                return;
            }

            var cliente = await _repositorio.ObtenerClienteBorradoPorId(idCliente);

            if (cliente == null)
            {
                respuesta.Mensaje = "Cliente no encontrado o no está eliminado";
                await _presentador.Manejar(respuesta);
                return;
            }

            await _repositorio.RestaurarCliente(idCliente);
            await _repositorio.GuardarCambios();

            respuesta.IdClienteRestaurado = idCliente;
            respuesta.Mensaje = "Cliente restaurado correctamente";

            await _presentador.Manejar(respuesta);
        }
    }
}