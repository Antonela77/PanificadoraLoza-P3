using PracticaReglasDeNegocio.DTOs.VentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.VentaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;

namespace PracticaControladores.VentaControladores
{
    public class CrearVentaControlador : ICrearVentaControlador
    {
        private readonly ICrearVentaPuertoDeEntrada _puertoDeEntrada;
        private readonly ICrearVentaPuertoDeSalida _presentador;

        public CrearVentaControlador(ICrearVentaPuertoDeEntrada puertoDeEntrada, ICrearVentaPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<CrearVentaEnvoltorio> CrearVenta(CrearVentaSolicitudDTO solicitud)
        {
            await _puertoDeEntrada.Manejar(solicitud);
            return _presentador.VentaCreada;
        }
    }
}
