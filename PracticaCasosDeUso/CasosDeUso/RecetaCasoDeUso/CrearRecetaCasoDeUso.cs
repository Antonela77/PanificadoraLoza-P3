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
    public class CrearRecetaCasoDeUso : ICrearRecetaPuertoDeEntrada
    {
        private static readonly string[] UnidadesValidas = { "Unidades", "Kilogramos", "Docenas" };

        private readonly IRecetaRepositorio _repositorio;
        private readonly ICrearRecetaPuertoDeSalida _presentador;

        public CrearRecetaCasoDeUso(IRecetaRepositorio repositorio, ICrearRecetaPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(CrearRecetaSolicitudDTO solicitud)
        {
            var respuesta = new CrearRecetaEnvoltorio();
            var errores = new List<ValidacionErrorDTO>();

            if (solicitud.IdProducto <= 0)
            {
                errores.Add(new ValidacionErrorDTO { PropertyName = "IdProducto", ErrorMessage = "El producto es obligatorio." });
                respuesta.ErroresValidacion = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            var recetaExistente = await _repositorio.ObtenerRecetaPorProducto(solicitud.IdProducto);
            if (recetaExistente != null)
            {
                errores.Add(new ValidacionErrorDTO { PropertyName = "IdProducto", ErrorMessage = "Ya existe una receta para ese producto." });
                respuesta.ErroresValidacion = errores;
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

                if (solicitud.Ingredientes == null || solicitud.Ingredientes.Count == 0)
                    throw new Exception("Debe agregar al menos un ingrediente.");

                foreach (var ing in solicitud.Ingredientes)
                {
                    Validador.Contra(ing.Nombre, "Nombre del ingrediente").NotNullOrEmpty().MaxLength(45);
                    Validador.Contra(ing.Unidad, "Unidad del ingrediente").NotNullOrEmpty().MaxLength(45);
                    if (ing.Cantidad <= 0)
                        throw new Exception($"La cantidad del ingrediente '{ing.Nombre}' debe ser mayor a cero.");
                }
            }
            catch (Exception ex)
            {
                errores.Add(new ValidacionErrorDTO { PropertyName = "Receta", ErrorMessage = ex.Message });
                respuesta.ErroresValidacion = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            var receta = new Receta
            {
                IdProducto = solicitud.IdProducto,
                UnidadBase = solicitud.UnidadBase.Trim(),
                CantidadBase = solicitud.CantidadBase,
                FechaCreado = DateTime.Now,
                FechaActualizado = DateTime.Now
            };

            await _repositorio.CrearReceta(receta);
            await _repositorio.GuardarCambios();

            // Guardar ingredientes
            foreach (var ing in solicitud.Ingredientes)
            {
                var ingrediente = new IngredienteReceta
                {
                    IdReceta = receta.Id,
                    Nombre = ing.Nombre.Trim(),
                    Cantidad = ing.Cantidad,
                    Unidad = ing.Unidad.Trim(),
                    FechaCreado = DateTime.Now,
                    FechaActualizado = DateTime.Now
                };
                await _repositorio.CrearIngrediente(ingrediente);
            }

            await _repositorio.GuardarCambios();

            respuesta.IdReceta = receta.Id;
            await _presentador.Manejar(respuesta);
        }
    }
}