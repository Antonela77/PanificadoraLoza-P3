using PracticaPresentadores.UnidadVentaPresentadores;
using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.UnidadVentaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada;

namespace PracticaControladores.UnidadVentaControladores
{
    public class ObtenerUnidadesVentaControlador : IObtenerUnidadesVentaControlador
    {
        private readonly IObtenerUnidadesVentaPuertoDeEntrada _casoDeUso;
        private readonly ObtenerUnidadesVentaPresentador _presentador;

        public ObtenerUnidadesVentaControlador(
            IObtenerUnidadesVentaPuertoDeEntrada casoDeUso,
            ObtenerUnidadesVentaPresentador presentador)
        {
            _casoDeUso = casoDeUso;
            _presentador = presentador;
        }

        public async Task<UnidadVentaObtenerEnvoltorio> ObtenerUnidadesVenta(int idTipoProducto)
        {
            await _casoDeUso.Manejar(idTipoProducto);
            return _presentador.UnidadesObtenidas;
        }
    }
}