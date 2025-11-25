using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Proyecto2Api.Models
{
    public class clsCursosCuatrimestrescs
    {
        [Key]
        public int IdCursoCuatrimestre { get; set; }
        public int IdCurso { get; set; }
        public int IdCuatrimestre { get; set; }
    }
}