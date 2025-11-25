using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto2Api.Models
{
    // Clase que representa el detalle completo de un estudiante
    public class clsDetallesEstudiante
    {
        public int IdEstudiante { get; set; }
        public string Identificacion { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Provincia { get; set; }
        public string Canton { get; set; }
        public string Distrito { get; set; }
        public string Email { get; set; }
        public bool Activo { get; set; }

        // Lista de cursos en los que el estudiante está matriculado
        public List<clsCursoMatriculadoV> CursosMatriculados { get; set; }
    }
}