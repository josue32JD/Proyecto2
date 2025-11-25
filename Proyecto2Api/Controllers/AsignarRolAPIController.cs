using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Proyecto2Api.Models;
using Proyecto2Api.Utilidades;
using Proyecto2Api.DAL;
using Microsoft.AspNetCore.Authorization;
using System.Data;

namespace Proyecto2Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AsignarRolAPIController : ControllerBase
    {
        [HttpGet]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Index()
        {
            try
            {
                DalUsuarioRoles dal = new DalUsuarioRoles();
                List <clsDocenteConRoles> lista = dal.Index("listar");
                return Ok(lista);
            }catch(Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al mostrar", detalle = e.Message});
            }
        }

        // Obtener roles de un docente específico
        [HttpGet("docente/{idDocente}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Details(int idDocente)
        {
            try
            {
                DalUsuarioRoles dal = new DalUsuarioRoles();
                List<clsUsuarioRol> roles = dal.ObtenerRolesDocenteID(idDocente);
                return Ok(roles);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al obtener roles del docente", detalle = e.Message });
            }
        }

        // Asignar un rol a un docente
        [HttpPost("asignar")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Create([FromBody] clsAsignarRol datos)
        {
            try
            {
                // Validar datos
                if (datos.IdDocente <= 0 || datos.IdRol <= 0)
                {
                    return BadRequest(new { mensaje = "Datos inválidos" });
                }

                DalUsuarioRoles dal = new DalUsuarioRoles();

                int idAdmin = AutenticacionHelper.ObtenerIdDocenteActual(HttpContext);

                int resultado = dal.CrearAsignarRol(datos.IdDocente, datos.IdRol, idAdmin);

                if (resultado > 0)
                {
                    BitacoraHelper.Registrar(HttpContext, $"Asignó rol '{datos.NombreRol}' al docente ID:{datos.IdDocente}","Gestión de Usuarios");
                    return Ok(new { mensaje = "Rol asignado exitosamente" });
                }
                else
                {
                    return BadRequest(new { mensaje = "No se pudo asignar el rol. Puede que ya lo tenga asignado." });
                }
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al asignar rol", detalle = e.Message });
            }
        }

        // Quitar un rol a un docente
        [HttpPut("quitar")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Edit([FromBody] clsQuitarRol datos)
        {
            try
            {
                // Validar datos
                if (datos.IdUsuarioRol <= 0)
                {
                    return BadRequest(new { mensaje = "Datos inválidos" });
                }

                DalUsuarioRoles dal = new DalUsuarioRoles();

                int idAdmin = AutenticacionHelper.ObtenerIdDocenteActual(HttpContext);

                int resultado = dal.EditQuitarRol(datos.IdUsuarioRol, idAdmin);

                if (resultado > 0)
                {
                    BitacoraHelper.Registrar(HttpContext,$"Edito el rol al docente ID:{datos.IdDocente}","Gestión de Usuarios");
                    return Ok(new { mensaje = "Rol removido exitosamente" });
                }
                else
                {
                    return BadRequest(new { mensaje = "No se pudo quitar el rol" });
                }
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al quitar rol", detalle = e.Message });
            }
        }

        [HttpGet("verificar/{idDocente}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult VerificarRoles(int idDocente)
        {
            try
            {
                DalUsuarioRoles dal = new DalUsuarioRoles();
                List<clsUsuarioRol> roles = dal.ObtenerRolesDocenteID(idDocente);

                return Ok(new{ tieneRoles = roles.Count > 0, cantidadRoles = roles.Count,roles = roles});
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al verificar roles", detalle = e.Message });
            }
        }
    }
}

