using Newtonsoft.Json;

namespace Proyecto2Api.Models
{
    // Clase para manejar la configuración de intentos de login
    public class clsControlIntentosLoginConfig
    {
        public int MaxIntentos { get; set; }
        public int MinutosBloqueo { get; set; }

        //// Método para cargar la configuración desde un archivo JSON
        //public static clsControlIntentosLoginConfig Cargar(string ruta)
        //{
        //    // Si el archivo no existe, se devuelve una configuración por defecto
        //    if (!System.IO.File.Exists(ruta))
        //    {
        //        return new clsControlIntentosLoginConfig { MaxIntentos = 5, MinutosBloqueo = 1 };
        //    }

        //    // Leer el contenido del archivo JSON
        //    string json = System.IO.File.ReadAllText(ruta);

        //    // Deserializar el contenido JSON a un objeto clsControlIntentosLoginConfig
        //    return JsonConvert.DeserializeObject<clsControlIntentosLoginConfig>(json);
        //}
    }
}