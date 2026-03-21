using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.ClientePuertosDeEntrada
{
    public interface IObtenerClientePorIdPuertoDeEntrada
    {
        Task Manejar(int idClientePorId); // Este metodo va a  manejar la obtención de un cliente por su ID,
        // y recibe un parámetro idClientePorId que indica el ID del cliente a obtener.
    }
}

























/// Este Input Port se utiliza para recuperar información sobre un cliente en específico por su id 

/// El método Manejar recibiría el Id del cliente y devolvería un objeto que contiene los detalles del cliente.

/// <param name="idClientePorId">Id del cliente a buscar.</param>
/// <returns>Detalles del cliente.</returns>