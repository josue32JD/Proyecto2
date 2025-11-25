using Proyecto2Api.DAL;
using Proyecto2Api.Models;
using System.Security.Claims;

namespace Proyecto2Api.Utilidades
{
    // Clase helper para registrar acciones de los usuarios en la bitácora
    public class BitacoraHelper
    {
        // Registrar acción en bitácora
        public static void Registrar(HttpContext context, string accion, string modulo)
        {
            try
            {
                // Usar AutenticacionHelper para obtener info del usuario
                string usuario = AutenticacionHelper.ObtenerUsuarioActual(context);
                int idDocente = AutenticacionHelper.ObtenerIdDocenteActual(context);

                // Obtener IP
                var ip = context.Connection.RemoteIpAddress?.ToString();

              

                // Crear registro
                clsBitacora bitacora = new clsBitacora
                {
                    IdDocente = idDocente,
                    Usuario = usuario,
                    Accion = accion,
                    Modulo = modulo,
                    FechaHora = DateTime.Now,
                    DireccionIP = ip
                };

                DalBitacora dal = new DalBitacora();
                dal.Crear(bitacora);
            }
            catch
            {
               
            }
        }
    }
}

