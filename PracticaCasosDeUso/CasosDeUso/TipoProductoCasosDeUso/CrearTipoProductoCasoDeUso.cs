using Practica.Entidades.Entidades;
using Practica.Validaciones;
using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.TipoProductoCasosDeUso
{
    public class CrearTipoProductoCasoDeUso : ICrearTipoProductoPuertoDeEntrada
    {
        private readonly ITipoProductoRepositorio _tipoProductoRepositorio;
        private readonly ICrearTipoProductoPuertoDeSalida _tipoProductoPresentador;

        public CrearTipoProductoCasoDeUso(ITipoProductoRepositorio tipoProductoRepositorio,
                                         ICrearTipoProductoPuertoDeSalida tipoProductoPresentador)
        {
            _tipoProductoRepositorio = tipoProductoRepositorio;
            _tipoProductoPresentador = tipoProductoPresentador;
        }

        public async Task Manejar(CrearTipoProductoSolicitudDTO tipoProductoDTO)
        {
            var errores = new List<ValidacionErrorDTO>();// Lista para almacenar errores de validación
            var tipoProductoRespuesta = new CrearTipoProductoEnvoltorio();// Crear el envoltorio de respuesta
            var listaTipos = await _tipoProductoRepositorio.ObtenerTodosTipoProducto(); // Obtener todos los tipos de productos existentes
            var tipoNormalizado = tipoProductoDTO.TipoProd.Trim().ToUpperInvariant();// Normalizar el tipo de producto recibido
            bool tipoExiste = listaTipos.Any(t => t.Tipo.Trim().ToUpperInvariant() == tipoNormalizado);// Verificar si el tipo de producto ya existe

            if (tipoExiste)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Producto",
                    ErrorMessage = "Ya existe un tipo de producto con ese nombre."
                });

                tipoProductoRespuesta.ErroresValidacion = errores;
                await _tipoProductoPresentador.Manejar(tipoProductoRespuesta);
                return;
            }
            // Validaciones básicas
            try
            {
                Validador.Contra(tipoProductoDTO.TipoProd, "Tipo")
                    .NotNullOrEmpty()
                    .MinLength(3)
                    .MaxLength(50);
            }
            catch (Exception ex)
            {
                errores.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Producto",
                    ErrorMessage = ex.Message
                });
                tipoProductoRespuesta.ErroresValidacion = errores;
                await _tipoProductoPresentador.Manejar(tipoProductoRespuesta);
                return;
            }

            // Crear entidad
            var tipoProducto = new Producto
            {
                Tipo = tipoNormalizado, // Normalizar el tipo de producto osea quitar espacios y poner en mayusculas
                Descripcion = tipoProductoDTO.Descripcion?.Trim(),
                FechaCreado = DateTime.Now,
                FechaActualizado = DateTime.Now
            };


            await _tipoProductoRepositorio.CrearTipoProducto(tipoProducto);
            await _tipoProductoRepositorio.GuardarCambios();

            tipoProductoRespuesta.IdTipoProducto = tipoProducto.Id;
            await _tipoProductoPresentador.Manejar(tipoProductoRespuesta);
        }
    }
}
