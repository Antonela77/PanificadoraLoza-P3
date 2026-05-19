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

            // Verificar que no exista ya una receta para ese producto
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
                if (solicitud.CantidadBase <= 0)
                    throw new Exception("La cantidad base debe ser mayor a cero.");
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

            respuesta.IdReceta = receta.Id;
            await _presentador.Manejar(respuesta);
        }
    }
}