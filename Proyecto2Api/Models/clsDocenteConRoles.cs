namespace Proyecto2Api.Models
{
    public class clsDocenteConRoles
    {
        public int IdDocente { get; set; }
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public bool DocenteActivo { get; set; }
        public string RolesAsignados { get; set; } 
        public List<string> ListaRoles { get; set; } 
    }
}
