namespace PracticaReglasDeNegocio.Interfaces.Gateways.PuertosDeSalida.PresentacionPuertosDeSalida
{

    public interface IObtenerPresentacionesPuertoDeSalida
    {
        Task Manejar(List<PresentacionRespuestaDTO> presentaciones);
    }
}