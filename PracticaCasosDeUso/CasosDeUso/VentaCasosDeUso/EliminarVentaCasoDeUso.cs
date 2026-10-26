using Practica.Entidades.Enums;
using PracticaReglasDeNegocio.DTOs.ValidacionDTO;
using PracticaReglasDeNegocio.DTOs.VentaDTOs;
using PracticaReglasDeNegocio.Envoltorios.VentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.VentaPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.VentaPuertosDeSalida;
using PracticaReglasDeNegocio.Interfaces.Repositorios;

namespace PracticaCasosDeUso.CasosDeUso.VentaCasosDeUso
{
    // Las ventas NO se borran: se anulan, y queda registrado quien, cuando y por que (auditoria).
    public class EliminarVentaCasoDeUso : IEliminarVentaPuertoDeEntrada
    {
        private readonly IVentaRepositorio _repositorio;
        private readonly IEliminarVentaPuertoDeSalida _presentador;

        public EliminarVentaCasoDeUso(IVentaRepositorio repositorio, IEliminarVentaPuertoDeSalida presentador)
        {
            _repositorio = repositorio;
            _presentador = presentador;
        }

        public async Task Manejar(EliminarVentaSolicitudDTO solicitud)
        {
            var respuesta = new EliminarVentaEnvoltorio();
            var errores = new List<ValidacionErrorDTO>();

            if (string.IsNullOrWhiteSpace(solicitud.MotivoAnulacion))
                errores.Add(new ValidacionErrorDTO { PropertyName = "MotivoAnulacion", ErrorMessage = "Debe indicar el motivo de la anulación." });
            else if (solicitud.MotivoAnulacion.Trim().Length > 200)
                errores.Add(new ValidacionErrorDTO { PropertyName = "MotivoAnulacion", ErrorMessage = "El motivo no puede superar los 200 caracteres." });

            if (solicitud.IdUsuario <= 0)
                errores.Add(new ValidacionErrorDTO { PropertyName = "IdUsuario", ErrorMessage = "No se pudo identificar al usuario." });

            var venta = await _repositorio.ObtenerVentaPorId(solicitud.IdVenta);
            if (venta == null)
                errores.Add(new ValidacionErrorDTO { PropertyName = "IdVenta", ErrorMessage = "La venta no existe." });
            else if (venta.Estado == EstadoVenta.Anulada)
                errores.Add(new ValidacionErrorDTO { PropertyName = "IdVenta", ErrorMessage = "La venta ya está anulada." });

            if (errores.Count > 0 || venta == null)
            {
                respuesta.ErroresValidacion = errores;
                await _presentador.Manejar(respuesta);
                return;
            }

            venta.Estado = EstadoVenta.Anulada;
            venta.MotivoAnulacion = solicitud.MotivoAnulacion.Trim();
            venta.ActualizadoPor = solicitud.IdUsuario;
            venta.FechaActualizado = DateTime.Now;

            await _repositorio.GuardarCambios();

            respuesta.IdVenta = venta.Id;
            respuesta.Mensaje = "Venta anulada correctamente.";
            await _presentador.Manejar(respuesta);
        }
    }
}
