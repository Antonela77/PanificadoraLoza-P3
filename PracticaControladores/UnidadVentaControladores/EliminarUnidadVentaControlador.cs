using PracticaPresentadores.UnidadVentaPresentadores;
using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.UnidadVentaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada;

namespace PracticaControladores.UnidadVentaControladores
{
    public class EliminarUnidadVentaControlador : IEliminarUnidadVentaControlador
    {
        private readonly IEliminarUnidadVentaPuertoDeEntrada _casoDeUso;
        private readonly EliminarUnidadVentaPresentador _presentador;

        public EliminarUnidadVentaControlador(
            IEliminarUnidadVentaPuertoDeEntrada casoDeUso,
            EliminarUnidadVentaPresentador presentador)
        {
            _casoDeUso = casoDeUso;
            _presentador = presentador;
        }

        public async Task<UnidadVentaEliminarEnvoltorio> EliminarUnidadVenta(int idUnidadVenta)
        {
            await _casoDeUso.Manejar(idUnidadVenta);
            return _presentador.UnidadEliminada;
        }
    }
}