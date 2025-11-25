using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto2Api.Models
{
    public class clsEstadisticas
    {
        public int TotalEstudiantes { get; set; }
        public int Evaluados { get; set; }
        public decimal PorcentajeParticipacion { get; set; }
        public int Aprobados { get; set; }
        public int Reprobados { get; set; }
        public decimal PorcentajeAprobacion { get; set; }
        public decimal PromedioGeneral { get; set; }
        public int ParticipacionAlta { get; set; }
        public int ParticipacionMedia { get; set; }
        public int ParticipacionBaja { get; set; }
    }
}