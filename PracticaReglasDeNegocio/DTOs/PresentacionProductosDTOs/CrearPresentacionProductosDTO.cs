using Practica.Entidades.Enums;

namespace PracticaReglasDeNegocio.DTOs.PresentacionDTOs
{
    // DTO para crear una presentación nueva
    public class CrearPresentacionDTO
    {
        public int IdTipoProducto { get; set; }
        public UnidadVenta Unidad { get; set; }
        public decimal Precio { get; set; }
    }