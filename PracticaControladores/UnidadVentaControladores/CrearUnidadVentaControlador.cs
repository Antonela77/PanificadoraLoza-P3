using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.UnidadVentaControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida;
namespace PracticaControladores.UnidadVentaControladores
{
    public class CrearUnidadVentaControlador : ICrearUnidadVentaControlador
    {
        private readonly ICrearUnidadVentaPuertoDeEntrada _casoDeUso;
        private readonly ICrearUnidadVentaPuertoDeSalida _presentador;

        public CrearUnidadVentaControlador(
            ICrearUnidadVentaPuertoDeEntrada casoDeUso,
            ICrearUnidadVentaPuertoDeSalida presentador)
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