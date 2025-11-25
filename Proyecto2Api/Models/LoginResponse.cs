namespace Proyecto2Api.Models
{
    public class LoginResponse
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public string Token { get; set; }
        public DateTime Expira { get; set; }
        public int IdDocente { get; set; }
        public string Usuario { get; set; }
        public List<string> Roles { get; set; }
    }
}
