using PracticaReglasDeNegocio.DTOs.VentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.VentaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;

namespace PracticaControladores.VentaControladores
{
    public class EditarVentaControlador : IEditarVentaControlador
    {
        private readonly IEditarVentaPuertoDeEntrada _puertoDeEntrada;
        private readonly IEditarVentaPuertoDeSalida _presentador;

        public EditarVentaControlador(IEditarVentaPuertoDeEntrada puertoDeEntrada, IEditarVentaPuertoDeSalida presentador)
        {
            _puertoDeEntrada = puertoDeEntrada;
            _presentador = presentador;
        }

        public async Task<EditarVentaEnvoltorio> EditarVenta(EditarVentaSolicitudDTO solicitud)
        {
            await _puertoDeEntrada.Manejar(solicitud);
            return _presentador.VentaEditada;
        }
    }
}
