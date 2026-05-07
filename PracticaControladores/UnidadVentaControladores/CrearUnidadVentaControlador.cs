using PracticaPresentadores.UnidadVentaPresentadores;
using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.UnidadVentaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada;
namespace PracticaControladores.UnidadVentaControladores
{
    public class CrearUnidadVentaControlador : ICrearUnidadVentaControlador
    {
        private readonly ICrearUnidadVentaPuertoDeEntrada _casoDeUso;
        private readonly CrearUnidadVentaPresentador _presentador;

        public CrearUnidadVentaControlador(
            ICrearUnidadVentaPuertoDeEntrada casoDeUso,
            CrearUnidadVentaPresentador presentador)
        {
            _casoDeUso = casoDeUso;
            _presentador = presentador;
        }

        public async Task<UnidadVentaCrearEnvoltorio> CrearUnidadVenta(CrearUnidadVentaDTO dto)
        {
            await _casoDeUso.Manejar(dto);
            return _presentador.UnidadCreada;
        }
    }
}