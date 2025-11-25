using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto2Api.Models
{
    // Clase que representa los intentos de inicio de sesión de un usuario
    public class clsIntentosLogin
    {
        public string Usuario { get; set; }
        public int IntentosFallidos { get; set; }
        public bool Bloqueado { get; set; }
        public DateTime? FechaDesbloqueo { get; set; }

    }
}