using PracticaReglasDeNegocio.DTOs.TipoProductoDTOs;
using PracticaReglasDeNegocio.Envoltorios.TipoProductoEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.TipoProductoControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.TipoProductoPuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.TipoProductoPuertosDeSalida;

namespace PracticaControladores.TipoProductoControladores
{
    public class CrearTipoProductoControlador : ICrearTipoProductoControlador
    {
        readonly ICrearTipoProductoPuertoDeEntrada _creartipoproductopuertodeentrada;
        readonly ICrearTipoProductoPuertoDeSalida _presentador;

        public CrearTipoProductoControlador(ICrearTipoProductoPuertoDeEntrada creartipoproductopuertodeentrada, ICrearTipoProductoPuertoDeSalida presentador)
        {
            _creartipoproductopuertodeentrada = creartipoproductopuertodeentrada;
            _presentador = presentador;//asigna los objetos a campos privados
        }

        public async Task<CrearTipoProductoEnvoltorio> CrearTipoProducto(CrearTipoProductoSolicitudDTO crearTipoProductoSolicitud) // recibe CrearTipoProductoSolicitud
        {
            await _creartipoproductopuertodeentrada.Manejar(crearTipoProductoSolicitud);//llama al puerto de entrada del caso de uso CrearTipoProductoCasoDeUso y le pasa el objeto CrearTipoProductoSolicitudDTO para que maneje la creación del tipo de producto
            return _presentador.TipoProductoCreado; //retorna el envoltorio del tipo de producto creado
        }
    }
}
