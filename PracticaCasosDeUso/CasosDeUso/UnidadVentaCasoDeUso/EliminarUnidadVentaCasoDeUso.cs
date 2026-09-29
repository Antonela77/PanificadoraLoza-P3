using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.UnidadVentaCasoDeUso
{
    public class EliminarUnidadVentaCasoDeUso : IEliminarUnidadVentaPuertoDeEntrada
    {
        private readonly IUnidadVentaRepositorio _repositorio;
        private readonly IEliminarUnidadVentaPuertoDeSalida _presentador;

        public EliminarUnidadVentaCasoDeUso(
            IUnidadVentaRepositorio repositorio,
            IEliminarUnidadVentaPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(int idUnidadVenta)
        {
            var respuesta = new UnidadVentaEliminarEnvoltorio();

            var unidad = await _repositorio.ObtenerPorId(idUnidadVenta);

            if (unidad == null)
            {
                respuesta.Errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdUnidadVenta",
                    ErrorMessage = "La unidad de venta no existe o fue eliminada."
                });
                await _presentador.Manejar(respuesta);
                return;
            }

            await _repositorio.BorrarUnidadVenta(idUnidadVenta);
            await _repositorio.GuardarCambios();

            respuesta.Eliminado = true;
            respuesta.Mensaje = "Unidad de venta eliminada correctamente.";
            await _presentador.Manejar(respuesta);
        }
    }
}