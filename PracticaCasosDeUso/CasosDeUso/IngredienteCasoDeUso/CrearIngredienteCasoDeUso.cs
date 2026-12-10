using Practica.Entidades.Entidades;
using Practica.Validaciones;
using PracticaReglasDeNegocio.DTOs.RecetaDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.RecetaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.RecetaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.RecetaCasosDeUso
{
    public class CrearIngredienteCasoDeUso : ICrearIngredientePuertoDeEntrada
    {
        private static readonly string[] UnidadesValidas = { "Gramos", "Kilogramos", "Mililitros", "Litros", "Unidades" };

        private readonly IRecetaRepositorio _repositorio;
        private readonly ICrearIngredientePuertoDeSalida _presentador;

        public CrearIngredienteCasoDeUso(IRecetaRepositorio repositorio, ICrearIngredientePuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(CrearIngredienteSolicitudDTO solicitud)
        {
            var respuesta = new CrearIngredienteEnvoltorio();
            var errores = new List<ValidacionErrorDTO>();

            var receta = await _repositorio.ObtenerRecetaPorId(solicitud.IdReceta);
            if (receta == null)
            {
                errores.Add(new ValidacionErrorDTO { PropertyName = "IdReceta", ErrorMessage = "La receta no existe." });
                respuesta.ErroresValidacion = errores;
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
                respuesta.ErroresValidacion = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            var ingrediente = new IngredienteReceta
            {
                IdReceta = solicitud.IdReceta,
                Nombre = solicitud.Nombre.Trim(),
                Cantidad = solicitud.Cantidad,
                Unidad = solicitud.Unidad.Trim(),
                FechaCreado = DateTime.Now,
                FechaActualizado = DateTime.Now
            };

            await _repositorio.CrearIngrediente(ingrediente);
            await _repositorio.GuardarCambios();

            respuesta.IdIngrediente = ingrediente.Id;
            await _presentador.Manejar(respuesta);
        }
    }
}