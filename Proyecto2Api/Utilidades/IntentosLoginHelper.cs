using Newtonsoft.Json;
using Proyecto2Api.Models;

namespace Proyecto2Api.Utilidades
{
    public class IntentosLoginHelper
    {
        private readonly string _rutaIntentos;
        private readonly string _rutaConfig;

        public IntentosLoginHelper(IWebHostEnvironment env)
        {
            _rutaIntentos = Path.Combine(env.ContentRootPath, "App_Data", "IntentosLoggin.json");
            _rutaConfig = Path.Combine(env.ContentRootPath, "App_Data", "LoginConfig.json");
        }

        public clsControlIntentosLoginConfig CargarConfig()
        {
            if (!File.Exists(_rutaConfig))
            {
                return new clsControlIntentosLoginConfig
                {
                    MaxIntentos = 5,
                    MinutosBloqueo = 1
                };
            }

            string json = File.ReadAllText(_rutaConfig);
            return JsonConvert.DeserializeObject<clsControlIntentosLoginConfig>(json);
        }

        public List<clsIntentosLogin> CargarIntentos()
        {
            if (!File.Exists(_rutaIntentos))
            {
                return new List<clsIntentosLogin>();
            }
                
            string contenido = File.ReadAllText(_rutaIntentos);

            if (string.IsNullOrWhiteSpace(contenido))
            {
                return new List<clsIntentosLogin>();
            }   

            return JsonConvert.DeserializeObject<List<clsIntentosLogin>>(contenido);
        }

        public void GuardarIntentos(List<clsIntentosLogin> lista)
        {
            string json = JsonConvert.SerializeObject(lista, Formatting.Indented);
            File.WriteAllText(_rutaIntentos, json);
        }
    }
}

