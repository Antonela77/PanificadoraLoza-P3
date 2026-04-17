// PracticaControladores/ClienteControladores/RestaurarClienteControlador.cs
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.ClienteControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;

namespace PracticaControladores.ClienteControladores
{
    public class RestaurarClienteControlador : IRestaurarClienteControlador
    {
        readonly IRestaurarClientePuertoDeEntrada _puertodeentrada;
        readonly IRestaurarClientePuertoDeSalida _presentador;

        public RestaurarClienteControlador(IRestaurarClientePuertoDeEntrada puertodeentrada, IRestaurarClientePuertoDeSalida presentador)
        {
            _puertodeentrada = puertodeentrada;
            _presentador = presentador;
        }

        public async Task<RestaurarClienteEnvoltorio> RestaurarCliente(int idCliente)
        {
            await _puertodeentrada.Manejar(idCliente);
            return _presentador.ClienteRestaurado;
        }
    }
}