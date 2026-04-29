using Practica.Entidades.Enums;

// DTO de respuesta — lo que devuelve la API al frontend
public class PresentacionRespuestaDTO
{
    public int IdPresentacion { get; set; }
    public int IdTipoProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public UnidadVenta Unidad { get; set; }
    public decimal Precio { get; set; }
}
