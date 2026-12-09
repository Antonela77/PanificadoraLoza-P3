using Practica.Validaciones;
using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.RecetaCasosDeUso
{
    public class ActualizarIngredienteCasoDeUso : IActualizarIngredientePuertoDeEntrada
    {
        private static readonly string[] UnidadesValidas = { "Gramos", "Kilogramos", "Mililitros", "Litros", "Unidades" };

        private readonly IRecetaRepositorio _repositorio;
        private readonly IActualizarIngredientePuertoDeSalida _presentador;

        public ActualizarIngredienteCasoDeUso(IRecetaRepositorio repositorio, IActualizarIngredientePuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(ActualizarIngredienteSolicitudDTO solicitud)
        {
            var respuesta = new ActualizarIngredienteEnvoltorio();
            var errores = new List<ValidacionErrorDTO>();

            var ingrediente = await _repositorio.ObtenerIngredientePorId(solicitud.IdIngrediente);
            if (ingrediente == null)
            {
                errores.Add(new ValidacionErrorDTO { PropertyName = "IdIngrediente", ErrorMessage = "El ingrediente no existe o fue eliminado." });
                respuesta.Errores = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            try
            {
                Validador.Contra(solicitud.Nombre, "Nombre").NotNullOrEmpty().MaxLength(45);
                Validador.Contra(solicitud.Unidad, "Unidad").NotNullOrEmpty().MaxLength(45);

                if (!UnidadesValidas.Contains(solicitud.Unidad?.Trim()))
                    throw new Exception("La unidad debe ser Gramos, Kilogramos, Mililitros, Litros o Unidades.");

                if (solicitud.Cantidad <= 0)
                    throw new Exception("La cantidad debe ser mayor a cero.");
            }
            catch (Exception ex)
            {
                errores.Add(new ValidacionErrorDTO { PropertyName = "Ingrediente", ErrorMessage = ex.Message });
                respuesta.Errores = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            ingrediente.Nombre = solicitud.Nombre.Trim();
            ingrediente.Cantidad = solicitud.Cantidad;
            ingrediente.Unidad = solicitud.Unidad.Trim();
            ingrediente.FechaActualizado = DateTime.Now;

            await _repositorio.GuardarCambios();

            respuesta.IdIngrediente = ingrediente.Id;
            respuesta.Mensaje = "Ingrediente actualizado correctamente.";
            await _presentador.Manejar(respuesta);
        }
    }
}