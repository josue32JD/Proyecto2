using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Web;

namespace Proyecto2Api.Models
{
    public class clsEvaluaciones
    {
        [Key]
        public int IdEvaluacion { get; set; }
        public int IdMatricula { get; set; }
        public decimal Nota { get; set; }
        public string TipoParticipacion { get; set; }
        public string Observaciones { get; set; }
        public string Estado { get; set; }
        public DateTime FechaEvaluacion { get; set; }
        public DateTime? FechaModificacion { get; set; }


        public int IdEstudiante { get; set; }
        public int IdCursoCuatrimestre { get; set; }

    }
}

