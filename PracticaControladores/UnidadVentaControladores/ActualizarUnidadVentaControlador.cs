using PracticaPresentadores.UnidadVentaPresentadores;
using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.UnidadVentaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada;
namespace PracticaControladores.UnidadVentaControladores
{
    public class ActualizarUnidadVentaControlador : IActualizarUnidadVentaControlador
    {
        private readonly IActualizarUnidadVentaPuertoDeEntrada _casoDeUso;
        private readonly ActualizarUnidadVentaPresentador _presentador;

        public ActualizarUnidadVentaControlador(
            IActualizarUnidadVentaPuertoDeEntrada casoDeUso,
            ActualizarUnidadVentaPresentador presentador)
        {
            _casoDeUso = casoDeUso;
            _presentador = presentador;
        }

        public async Task<UnidadVentaActualizarEnvoltorio> ActualizarUnidadVenta(ActualizarUnidadVentaDTO dto)
        {
            await _casoDeUso.Manejar(dto);
            return _presentador.UnidadActualizada;
        }
    }
}