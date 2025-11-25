namespace Proyecto2Api.Models
{
    public class CuatrimestreCursocs
    {
        public int IdCursoCuatrimestre { get; set; }
        public int IdCurso { get; set; }
        public int IdCuatrimestre { get; set; }
        public string Nombre { get; set; }
        public int Ano { get; set; }
        public int Numero { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool Activo { get; set; }
    }
}
