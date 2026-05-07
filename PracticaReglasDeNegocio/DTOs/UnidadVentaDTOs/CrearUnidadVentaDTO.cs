using Practica.Entidades.Enums;

namespace PracticaReglasDeNegocio.DTOs.UnidadVentaDTOs
{
    // lo que recibe la API para crear una unidad de venta nueva
    public class CrearUnidadVentaDTO
    {
        public int IdTipoProducto { get; set; }
        public UnidadVentaTipo Unidad { get; set; }
        public decimal Precio { get; set; }
    }
}