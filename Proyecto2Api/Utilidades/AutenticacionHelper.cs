using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Proyecto2Api.Utilidades
{
    // Clase helper para manejar autenticación y roles usando el JWT del usuario
    public class AutenticacionHelper
    {
        // Obtener ID del docente actual desde el JWT
        public static int ObtenerIdDocenteActual(HttpContext context)
        {
            // Obtiene la identidad del usuario desde el HttpContext (JWT)
            var identity = context.User.Identity as ClaimsIdentity;

            // Busca el claim llamado "IdDocente" que debería estar en el token
            var idDocenteClaim = identity?.FindFirst("IdDocente")?.Value;

            if (!string.IsNullOrEmpty(idDocenteClaim) && int.TryParse(idDocenteClaim, out int id))
            {
                // Si el claim existe y es un número válido, lo retorna
                return id;
            }
            return 0;
        }

        // Obtener el nombre de usuario actual desde el JWT
        public static string ObtenerUsuarioActual(HttpContext context)
        {
            var identity = context.User.Identity as ClaimsIdentity;
            // Retorna el claim "Usuario" o "Sistema" si no existe
            return identity?.FindFirst("Usuario")?.Value ?? "Sistema";
        }

        // Obtener el email del usuario actual
        public static string ObtenerEmailActual(HttpContext context)
        {
            var identity = context.User.Identity as ClaimsIdentity;
            // Retorna el email del claim estándar o vacío si no existe
            return identity?.FindFirst(ClaimTypes.Email)?.Value ?? "";
        }

        // Verificar si el usuario tiene un rol específico
        public static bool TieneRol(HttpContext context, string rol)
        {
            return context.User.IsInRole(rol);
        }

        // Verificar si el usuario tiene al menos uno de los roles especificados
        public static bool TieneAlgunRol(HttpContext context, params string[] roles)
        {
            foreach (var rol in roles)
            {
                if (context.User.IsInRole(rol))
                {
                    // Retorna true si el usuario tiene alguno de los roles
                    return true;
                }
            }
            return false;
        }

        // Obtener todos los roles del usuario actual
        public static List<string> ObtenerRolesActuales(HttpContext context)
        {
            var identity = context.User.Identity as ClaimsIdentity;
            var rolesClaims = identity?.FindAll(ClaimTypes.Role);

            List<string> roles = new List<string>();
            if (rolesClaims != null)
            {
                foreach (var claim in rolesClaims)
                {
                    roles.Add(claim.Value);
                }
            }
            return roles;
        }

        // Verificar si el usuario está autenticado
        public static bool EstaAutenticado(HttpContext context)
        {
            return context.User?.Identity?.IsAuthenticated ?? false;
        }
    }
}
