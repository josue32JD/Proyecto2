namespace Proyecto2Api.Models
{
    public class clsHistorialCurso
    {
        public int IdEvaluacion { get; set; }
        public int IdMatricula { get; set; }
        public decimal Nota { get; set; }
        public string TipoParticipacion { get; set; }
        public string Estado { get; set; }
        public DateTime? FechaEvaluacion { get; set; }
        public string NombreCurso { get; set; }
        public string CodigoCurso { get; set; }
        public string CuatrimestreCompleto { get; set; }
        public int Ano { get; set; }
        public int Numero { get; set; }
    }
}
