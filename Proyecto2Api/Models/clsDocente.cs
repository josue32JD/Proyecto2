using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Proyecto2Api.Models
{
    public class clsDocente
    {
        [Key]
        public int IdDocente { get; set; }

        public string Usuario { get; set; }

        public string Nombre { get; set; }

        public string Apellidos { get; set; }

        public string Email { get; set; }

        public bool Activo { get; set; }
        public string password { get; set; }
    }
}