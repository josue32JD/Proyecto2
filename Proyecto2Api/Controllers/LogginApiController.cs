using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Proyecto2Api.DAL;
using Proyecto2Api.Models;
using Proyecto2Api.Utilidades;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Proyecto2Api.Utilidades;

namespace Proyecto2Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogginApiController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IntentosLoginHelper _helper;
      
        public LogginApiController(IntentosLoginHelper helper, IConfiguration config)
        {
            _config = config;
            _helper = helper;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                // Configuración de intentos
                clsControlIntentosLoginConfig configIntentos = _helper.CargarConfig();
                int maxIntentos = configIntentos.MaxIntentos;
                int minutosBloqueo = configIntentos.MinutosBloqueo;

                // Cargar intentos previos
                List<clsIntentosLogin> intentos = _helper.CargarIntentos();
                clsIntentosLogin intentoUsuario = null;

                foreach (clsIntentosLogin item in intentos)
                {
                    if (item.Usuario.Equals(request.Usuario, StringComparison.OrdinalIgnoreCase))
                    {
                        intentoUsuario = item;
                        break;
                    }
                }

                //  Validar bloqueo
                if (intentoUsuario != null && intentoUsuario.Bloqueado)
                {
                    if (intentoUsuario.FechaDesbloqueo.HasValue &&
                        DateTime.Now < intentoUsuario.FechaDesbloqueo.Value)
                    {
                        return Unauthorized(new LoginResponse
                        {
                            Exito = false,
                            Mensaje = "Usuario bloqueado temporalmente."
                        });
                    }
                    else
                    {
                        // Desbloquear
                        intentoUsuario.Bloqueado = false;
                        intentoUsuario.IntentosFallidos = 0;
                        intentoUsuario.FechaDesbloqueo = null;
                        _helper.GuardarIntentos(intentos);
                    }
                }

                // Validar credenciales en BD
                DalLoggin dalLogin = new DalLoggin();
                clsDocente docente = dalLogin.ValidarCredenciales(request.Usuario, request.Contrasena);

                if (docente == null)
                {
                    // Intento fallido
                    if (intentoUsuario == null)
                    {
                        intentoUsuario = new clsIntentosLogin();
                        intentoUsuario.Usuario = request.Usuario;
                        intentoUsuario.IntentosFallidos = 1;
                        intentoUsuario.Bloqueado = false;

                        intentos.Add(intentoUsuario);
                    }
                    else
                    {
                        intentoUsuario.IntentosFallidos++;
                    }

                    // Bloquear si se excede el límite
                    if (intentoUsuario.IntentosFallidos >= maxIntentos)
                    {
                        intentoUsuario.Bloqueado = true;
                        intentoUsuario.FechaDesbloqueo = DateTime.Now.AddMinutes(minutosBloqueo);
                        _helper.GuardarIntentos(intentos);

                        return Unauthorized(new LoginResponse
                        {
                            Exito = false,
                            Mensaje = "Cuenta bloqueada por demasiados intentos."
                        });
                    }

                    _helper.GuardarIntentos(intentos);

                    return Unauthorized(new LoginResponse
                    {
                        Exito = false,
                        Mensaje = "Credenciales incorrectas."
                    });
                }

                // Reiniciar intentos al entrar
                if (intentoUsuario != null)
                {
                    intentoUsuario.IntentosFallidos = 0;
                    intentoUsuario.Bloqueado = false;
                    intentoUsuario.FechaDesbloqueo = null;
                    _helper.GuardarIntentos(intentos);
                }

                // Obtener roles reales
                DalRoles dalRoles = new DalRoles();
                List<clsRoles> rolesDocente = dalRoles.ObtenerRolesPorDocente(docente.IdDocente);

                List<string> roles = new List<string>();
                foreach (var r in rolesDocente)
                {
                    roles.Add(r.NombreRol);
                }

                // Generar JWT
                DateTime expira;
                string token = GenerarToken(docente, roles, out expira);

                // Registrar en bitácora
                clsBitacora bitacora = new clsBitacora();
                bitacora.IdDocente = docente.IdDocente;
                bitacora.Usuario = docente.Usuario;
                bitacora.Accion = "Inicio de sesión exitoso";
                bitacora.Modulo = "Loggin";
                bitacora.FechaHora = DateTime.Now;
                bitacora.DireccionIP = HttpContext.Connection.RemoteIpAddress.ToString();

                DalBitacora dalBitacora = new DalBitacora();
                int crear = dalBitacora.Crear(bitacora);


                //Detalles aca con control 
                if(crear > 0)
                {
                    // Respuesta final
                    LoginResponse respuesta = new LoginResponse();
                    respuesta.Exito = true;
                    respuesta.Mensaje = "Inicio de sesión exitoso";
                    respuesta.Token = token;
                    respuesta.Expira = expira;
                    respuesta.Usuario = docente.Usuario;
                    respuesta.IdDocente = docente.IdDocente;
                    respuesta.Roles = roles;

                    return Ok(respuesta);
                }
                else
                {
                    return BadRequest(new {mensaje = "Error al ingresar datos en bitacora"});
                }
            }
            catch (Exception ex)
            {
                LoginResponse res = new LoginResponse();
                res.Exito = false;
                res.Mensaje = "Error interno: " + ex.Message;
                return StatusCode(500, res);
            }
        }

        // GENERACIÓN DEL JWT

        private string GenerarToken(clsDocente docente, List<string> roles, out DateTime fechaExp)
        {
            SymmetricSecurityKey key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );

            SigningCredentials cred = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            List<Claim> claims = new List<Claim>();

            claims.Add(new Claim("IdDocente", docente.IdDocente.ToString()));
            claims.Add(new Claim("Usuario", docente.Usuario));
            claims.Add(new Claim("Nombre", docente.Nombre));
            claims.Add(new Claim("Apellidos", docente.Apellidos));
            claims.Add(new Claim("Email", docente.Email));

            foreach (string rol in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, rol));
            }

            fechaExp = DateTime.Now.AddMinutes(10); 

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: fechaExp,
                signingCredentials: cred
            );

            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
            return handler.WriteToken(token);
        }
    }

}

