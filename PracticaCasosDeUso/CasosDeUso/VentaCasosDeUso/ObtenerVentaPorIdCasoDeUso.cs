using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.VentaCasosDeUso
{
    public class ObtenerVentaPorIdCasoDeUso : IObtenerVentaPorIdPuertoDeEntrada
    {
        private readonly IVentaRepositorio _repositorio;
        private readonly IObtenerVentaPorIdPuertoDeSalida _presentador;

        public ObtenerVentaPorIdCasoDeUso(IVentaRepositorio repositorio, IObtenerVentaPorIdPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(int idVenta)
        {
            var respuesta = new ObtenerVentaPorIdEnvoltorio();
            var venta = await _repositorio.ObtenerVentaPorId(idVenta);

            if (venta == null)
            {
                respuesta.ErroresValidacion.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdVenta",
                    ErrorMessage = "La venta no existe."
                });
                await _presentador.Manejar(respuesta);
                return;
            }

            respuesta.Venta = VentaMapeador.ADto(venta);
            await _presentador.Manejar(respuesta);
        }
    }
}
