using PracticaReglasDeNegocio.DTOs.VentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.VentaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;

namespace PracticaControladores.VentaControladores
{
    public class EliminarVentaControlador : IEliminarVentaControlador
    {
        private readonly IEliminarVentaPuertoDeEntrada _puertoDeEntrada;
        private readonly IEliminarVentaPuertoDeSalida _presentador;

        public EliminarVentaControlador(IEliminarVentaPuertoDeEntrada puertoDeEntrada, IEliminarVentaPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<EliminarVentaEnvoltorio> EliminarVenta(EliminarVentaSolicitudDTO solicitud)
        {
            await _puertoDeEntrada.Manejar(solicitud);
            return _presentador.VentaEliminada;
        }
    }
}
