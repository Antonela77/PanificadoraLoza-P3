using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.RecetaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;

namespace PracticaControladores.RecetaControladores
{
    public class CrearRecetaControlador : ICrearRecetaControlador
    {
        private readonly ICrearRecetaPuertoDeEntrada _puertoDeEntrada;
        private readonly ICrearRecetaPuertoDeSalida _presentador;

        public CrearRecetaControlador(ICrearRecetaPuertoDeEntrada puertoDeEntrada, ICrearRecetaPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<CrearRecetaEnvoltorio> CrearReceta(CrearRecetaSolicitudDTO solicitud)
        {
            await _puertoDeEntrada.Manejar(solicitud);
            return _presentador.RecetaCreada;
        }
    }
}