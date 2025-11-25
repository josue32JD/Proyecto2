namespace Proyecto2Api.Models
{
    public class SolicitudEditarCurso
    {
        public int IdCurso { get; set; } 
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Codigo { get; set; }
        public int Creditos { get; set; }
        public bool Activo { get; set; }
        public List<int> IdsCuatrimestres { get; set; }
    }
}
