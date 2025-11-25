using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto2Api.Models
{
    public class clsCursoMatriculadoV
    {
        public int IdMatricula { get; set; }
        public string NombreCurso { get; set; }
        public string NombreCuatrimestre { get; set; }
        public DateTime FechaMatricula { get; set; }

        public decimal? Nota { get; set; }           
        public string Estado { get; set; }          
        public int? IdEvaluacion { get; set; }
    }
}