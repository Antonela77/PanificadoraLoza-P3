using PracticaReglasDeNegocio.Envoltorios.ClienteEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.ClientePuertosDeSalida;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaPresentadores.ClientePresentadores
{
    public class ObtenerClientePorIdPresentador : IObtenerClientePorIdPuertoDeSalida
    {
        public ObtenerClientePorIdEnvoltorio ClienteObtenido {  get; private set; }

        public ObtenerClientePorIdPresentador()
        {
            ClienteObtenido = new ObtenerClientePorIdEnvoltorio();
        }


        public Task Manejar (ObtenerClientePorIdEnvoltorio clienteObtenidoEnvoltorio)
        {
            ClienteObtenido = clienteObtenidoEnvoltorio;
            return Task.CompletedTask;
        }
    }
}
