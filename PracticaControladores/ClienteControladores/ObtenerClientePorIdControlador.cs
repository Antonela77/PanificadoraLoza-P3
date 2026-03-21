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
    public class ObtenerClientePorIdControlador : IObtenerClientePorIdControlador
    {
        private readonly IObtenerClientePorIdPuertoDeEntrada _obtenerclienteporidpuertodeentrada;
        private readonly IObtenerClientePorIdPuertoDeSalida _presentador;

        public ObtenerClientePorIdControlador(IObtenerClientePorIdPuertoDeEntrada obtenerclienteporidpuertodeentrada, IObtenerClientePorIdPuertoDeSalida presentador)
        {
            _obtenerclienteporidpuertodeentrada = obtenerclienteporidpuertodeentrada;
            _presentador = presentador;
        }
       
        public async Task<ObtenerClientePorIdEnvoltorio> ObtenerClientePorId(int IdCliente)
        {
            await _obtenerclienteporidpuertodeentrada.Manejar(IdCliente);
            return _presentador.ClienteObtenido;
        }
    }
}
