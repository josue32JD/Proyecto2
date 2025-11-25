namespace Proyecto2Api.Models
{
    public class CursoCompleto
    {
        // Datos del curso 
        public int IdCurso { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }
        public string Codigo { get; set; }
        public string Creditos { get; set; }

        // Cuatrimestres asociados 
        public List<CuatrimestreCursocs> Cuatrimestres { get; set; }
    }
}
