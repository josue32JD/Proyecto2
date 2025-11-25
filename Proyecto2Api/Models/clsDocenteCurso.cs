namespace Proyecto2Api.Models
{
    public class clsDocenteCurso
    {
        public int IdDocenteCurso { get; set; }
        public int IdDocente { get; set; }
        public string NombreDocente { get; set; }
        public string EmailDocente { get; set; }
        public int IdCurso { get; set; }
        public string NombreCurso { get; set; }
        public string CodigoCurso { get; set; }
        public int IdCuatrimestre { get; set; }
        public string NombreCuatrimestre { get; set; }
        public string Horario { get; set; }
        public DateTime FechaAsignacion { get; set; }
        public bool Activo { get; set; }
    }
}
