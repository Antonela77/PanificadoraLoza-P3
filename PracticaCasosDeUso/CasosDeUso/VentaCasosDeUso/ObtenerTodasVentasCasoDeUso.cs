using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.VentaCasosDeUso
{
    public class ObtenerTodasVentasCasoDeUso : IObtenerTodasVentasPuertoDeEntrada
    {
        private readonly IVentaRepositorio _repositorio;
        private readonly IObtenerTodasVentasPuertoDeSalida _presentador;

        public ObtenerTodasVentasCasoDeUso(IVentaRepositorio repositorio, IObtenerTodasVentasPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar()
        {
            var respuesta = new ObtenerTodasVentasEnvoltorio();
            var ventas = await _repositorio.ObtenerTodasVentas();

            respuesta.Ventas = ventas.Select(VentaMapeador.ADto).ToList();

            await _presentador.Manejar(respuesta);
        }
    }
}
