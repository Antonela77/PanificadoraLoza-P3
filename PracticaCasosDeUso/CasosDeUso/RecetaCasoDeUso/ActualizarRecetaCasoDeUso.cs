using Practica.Validaciones;
using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.RecetaCasosDeUso
{
    public class ActualizarRecetaCasoDeUso : IActualizarRecetaPuertoDeEntrada
    {
        private static readonly string[] UnidadesValidas = { "Unidades", "Kilogramos", "Docenas" };
        private readonly IRecetaRepositorio _repositorio;
        private readonly IActualizarRecetaPuertoDeSalida _presentador;

        public ActualizarRecetaCasoDeUso(IRecetaRepositorio repositorio, IActualizarRecetaPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(ActualizarRecetaSolicitudDTO solicitud)
        {
            var respuesta = new ActualizarRecetaEnvoltorio();
            var errores = new List<ValidacionErrorDTO>();

            var receta = await _repositorio.ObtenerRecetaPorId(solicitud.IdReceta);
            if (receta == null)
            {
                errores.Add(new ValidacionErrorDTO { PropertyName = "IdReceta", ErrorMessage = "La receta no existe o fue eliminada." });
                respuesta.Errores = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            try
            {
                Validador.Contra(solicitud.UnidadBase, "Unidad base").NotNullOrEmpty().MaxLength(45);

                if (!UnidadesValidas.Contains(solicitud.UnidadBase?.Trim()))
                    throw new Exception("La unidad base debe ser Unidades, Kilogramos o Docenas.");

                if (solicitud.CantidadBase <= 0)
                    throw new Exception("La cantidad base debe ser mayor a cero.");
            }
            catch (Exception ex)
            {
                errores.Add(new ValidacionErrorDTO { PropertyName = "Receta", ErrorMessage = ex.Message });
                respuesta.Errores = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            receta.UnidadBase = solicitud.UnidadBase.Trim();
            receta.CantidadBase = solicitud.CantidadBase;
            receta.FechaActualizado = DateTime.Now;

            await _repositorio.GuardarCambios();

            respuesta.IdReceta = receta.Id;
            respuesta.Mensaje = "Receta actualizada correctamente.";
            await _presentador.Manejar(respuesta);
        }
    }
}