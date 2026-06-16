using Practica.Entidades.Entidades;
using PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.UnidadVentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.UnidadVentaCasoDeUso
{
    public class CrearUnidadVentaCasoDeUso : ICrearUnidadVentaPuertoDeEntrada
    {
        private readonly IUnidadVentaRepositorio _repositorio;
        private readonly ICrearUnidadVentaPuertoDeSalida _presentador;

        public CrearUnidadVentaCasoDeUso(
            IUnidadVentaRepositorio repositorio,
            ICrearUnidadVentaPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(CrearUnidadVentaDTO solicitud)
        {
            var respuesta = new UnidadVentaCrearEnvoltorio();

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

            // verificar que no exista ya esa unidad para ese producto
            var existentes = await _repositorio.ObtenerPorTipoProducto(solicitud.IdTipoProducto);
            bool yaExiste = existentes.Any(u => u.Unidad == solicitud.Unidad);

            if (yaExiste)
            {
                respuesta.ErroresValidacion.Add(new ValidacionErrorDTO
                {
                    PropertyName = "Unidad",
                    ErrorMessage = $"Ya existe un precio para '{solicitud.Unidad}' en este producto."
                });
                await _presentador.Manejar(respuesta);
                return;
            }

            var nueva = new UnidadVenta
            {
                IdTipoProducto = solicitud.IdTipoProducto,
                Unidad = solicitud.Unidad,
                Precio = solicitud.Precio,
                FechaCreado = DateTime.Now,
                FechaActualizado = DateTime.Now,
                Borrado = false
            };

            await _repositorio.CrearUnidadVenta(nueva);
            await _repositorio.GuardarCambios();

            respuesta.Guardado = true;
            respuesta.Mensaje = "Unidad de venta creada correctamente.";
            await _presentador.Manejar(respuesta);
        }
    }
}