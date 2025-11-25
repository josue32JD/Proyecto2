using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json.Serialization;
using System.Web;

namespace Proyecto2Api.Models
{
    public class clsEstudientes
    {
        [Key]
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



        public int IdCurso { get; set; }
        public int IdCuatrimestre { get; set; }

        [JsonIgnore]
        //[NotMapped]
        public List<int>? IdCursosSeleccionados { get; set; }
        [JsonIgnore]
        public string? CursoNombre { get; set; }
        [JsonIgnore]
        public string? CuatrimestreNombre { get; set; }
        public DateTime FechaMatricula { get; set; }
        [JsonIgnore]
        public List<clsCurso>? Cursos { get; set; }

    }
}