namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeEntrada.RecetaPuertosDeEntrada
{
    public interface IObtenerRecetaPorIdPuertoDeEntrada
    {
        Task Manejar(int idReceta);
    }
}