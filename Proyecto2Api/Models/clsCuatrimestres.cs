using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Proyecto2Api.Models
{
    public class clsCuatrimestres
    {
        [Key]
        public int IdCuatrimestre { get; set; }
        public string Nombre { get; set; }
        public int Ano { get; set; }
        public int Numero { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool Activo { get; set; }
    }
}