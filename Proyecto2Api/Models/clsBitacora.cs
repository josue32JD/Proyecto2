namespace Proyecto2Api.Models
{
    public class clsBitacora
    {
        public int IdBitacora { get; set; }
        public int? IdDocente { get; set; }
        public string Usuario { get; set; }
        public string Accion { get; set; }
        public string Modulo { get; set; }
        public DateTime FechaHora { get; set; }
        public string DireccionIP { get; set; }
    }
}
