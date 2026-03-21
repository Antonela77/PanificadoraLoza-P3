using PracticaReglasDeNegocio.DTOs.ClienteDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada
{
    public interface ICrearClientePuertoDeEntrada 
    {
        Task Manejar(CrearClienteSolicitudDTO solicitudCrearCliente); 
        
    }
}
