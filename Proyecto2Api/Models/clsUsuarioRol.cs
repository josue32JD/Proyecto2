namespace Proyecto2Api.Models
{
    public class clsUsuarioRol
    {
        public int IdUsuarioRol { get; set; }
        public int IdDocente { get; set; }
        public int IdRol { get; set; }
        public string NombreRol { get; set; }
        public string DescripcionRol { get; set; }
        public DateTime FechaAsignacion { get; set; }
        public int? AsignadoPor { get; set; }
        public string AsignadoPorNombre { get; set; }
        public bool Activo { get; set; }
    }
}
