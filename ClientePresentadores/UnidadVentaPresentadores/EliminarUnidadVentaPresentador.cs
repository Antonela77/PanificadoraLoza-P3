using PracticaReglasDeNegocio.Envoltorios.UnidadVentaEnvoltorio;
using PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.UnidadVentaPuertosDeSalida;

namespace PracticaPresentadores.UnidadVentaPresentadores
{
    public class EliminarUnidadVentaPresentador : IEliminarUnidadVentaPuertoDeSalida
    {
        public UnidadVentaEliminarEnvoltorio UnidadEliminada { get; private set; } = new();

        public Task Manejar(UnidadVentaEliminarEnvoltorio envoltorio)
        {
            UnidadEliminada = envoltorio;
            return Task.CompletedTask;
        }
    }
}