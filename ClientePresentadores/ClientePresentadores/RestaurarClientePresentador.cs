// PracticaPresentadores/ClientePresentadores/RestaurarClientePresentador.cs
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;

namespace PracticaPresentadores.ClientePresentadores
{
    public class RestaurarClientePresentador : IRestaurarClientePuertoDeSalida
    {
        public RestaurarClienteEnvoltorio ClienteRestaurado { get; private set; }

        public RestaurarClientePresentador()
        {
            ClienteRestaurado = new RestaurarClienteEnvoltorio();
        }

        public Task Manejar(RestaurarClienteEnvoltorio envoltorio)
        {
            ClienteRestaurado = envoltorio;
            return Task.CompletedTask;
        }
    }
}