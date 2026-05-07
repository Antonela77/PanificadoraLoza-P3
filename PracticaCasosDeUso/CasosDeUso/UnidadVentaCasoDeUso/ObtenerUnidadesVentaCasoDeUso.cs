using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.UnidadVentaCasoDeUso
{
    public class ObtenerUnidadesVentaCasoDeUso : IObtenerUnidadesVentaPuertoDeEntrada
    {
        private readonly IUnidadVentaRepositorio _repositorio;
        private readonly IObtenerUnidadesVentaPuertoDeSalida _presentador;

        public ObtenerUnidadesVentaCasoDeUso(
            IUnidadVentaRepositorio repositorio,
            IObtenerUnidadesVentaPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(int idTipoProducto)
        {
            var respuesta = new UnidadVentaObtenerEnvoltorio();

            var unidades = await _repositorio.ObtenerPorTipoProducto(idTipoProducto);

            respuesta.Unidades = unidades.Select(u => new UnidadVentaRespuestaDTO
            {
                IdUnidadVenta = u.Id,
                IdTipoProducto = u.IdTipoProducto,
                NombreProducto = u.TipoProducto?.Tipo ?? string.Empty,
                Unidad = u.Unidad,
                Precio = u.Precio
            }).ToList();

            await _presentador.Manejar(respuesta);
        }
    }
}