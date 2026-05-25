using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.UnidadVentaCasoDeUso
{
    public class ActualizarUnidadVentaCasoDeUso : IActualizarUnidadVentaPuertoDeEntrada
    {
        private readonly IUnidadVentaRepositorio _repositorio;
        private readonly IActualizarUnidadVentaPuertoDeSalida _presentador;

        public ActualizarUnidadVentaCasoDeUso(
            IUnidadVentaRepositorio repositorio,
            IActualizarUnidadVentaPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(ActualizarUnidadVentaDTO solicitud)
        {
            var respuesta = new UnidadVentaActualizarEnvoltorio();

            if (solicitud.Precio <= 0)
            {
                respuesta.ErroresValidacion.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Precio",
                    ErrorMessage = "El precio debe ser mayor a cero."
                });
                await _presentador.Manejar(respuesta);
                return;
            }

            var unidad = await _repositorio.ObtenerPorId(solicitud.IdUnidadVenta);

            if (unidad == null)
            {
                respuesta.ErroresValidacion.Add(new ValidacionErrorDTO
                {
                    PropertyName = "IdUnidadVenta",
                    ErrorMessage = "La unidad de venta no existe o fue eliminada."
                });
                await _presentador.Manejar(respuesta);
                return;
            }

            // solo actualizamos el precio — la unidad no cambia
            unidad.Precio = solicitud.Precio;
            unidad.FechaActualizado = DateTime.Now;

            await _repositorio.GuardarCambios();

            respuesta.Actualizado = true;
            respuesta.Mensaje = "Precio actualizado correctamente.";
            await _presentador.Manejar(respuesta);
        }
    }
}