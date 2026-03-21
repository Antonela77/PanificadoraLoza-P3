namespace Practica.Entidades.Comun
{
    public class EntidadComun
    {
        public int Id { get; set; }
        public int? CreadoPor { get; set; }
        public DateTime FechaCreado { get; set; }
        public int? ActualizadoPor { get; set; }
        public DateTime FechaActualizado { get; set; }
        public bool Borrado { get; set; } //indica si fue eliminado lógicamente, true-false



    }
}
