using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Controladores.ClienteControladores;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaControladores.ClienteControladores
{
    
    public class CrearClienteControlador : ICrearClienteControlador
    {
        readonly ICrearClientePuertoDeEntrada _crearclientepuertodeentrada; 
        readonly ICrearClientePuertoDeSalida _presentador;

        public CrearClienteControlador(ICrearClientePuertoDeEntrada crearclientepuertodeentrada, ICrearClientePuertoDeSalida presentador)
        {
            _crearclientepuertodeentrada = crearclientepuertodeentrada;
            _presentador = presentador;//asigna los objetos a campos privados
        }

        public async Task<CrearClienteEnvoltorio> CrearCliente(CrearClienteSolicitudDTO crearClienteSolicitud) // recibe CrearClienteSolicitud
        {
            await _crearclientepuertodeentrada.Manejar(crearClienteSolicitud);//llama al puerto de entrada del caso de uso CrearClienteCasoDeUso y le pasa el objeto CrearClienteSolicitudDTO para que maneje la creación del cliente
            return _presentador.ClienteCreado; //retorna el envoltorio del cliente creado
        }
    }
}
