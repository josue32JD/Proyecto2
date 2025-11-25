using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Proyecto2Api.Models;
using Proyecto2Api.DAL;
using Proyecto2Api.Utilidades;
using Microsoft.AspNetCore.Authorization;
using System.Data;

namespace Proyecto2Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesApiController : ControllerBase
    {
        [HttpGet]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Index()
        {
            try
            {
                DalRoles dal = new DalRoles();
                List<clsRoles> lista = dal.Index("listar");
                return Ok(lista);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al listar", detalle = e.Message });
            }
        }

        [HttpGet("{id}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Details(int id)
        {
            try
            {
                DalRoles dal = new DalRoles();
                var rol = dal.DetallesRol(id);

                if (rol == null)
                {
                    return NotFound(new { mensaje = "Rol no encontrado" });
                }

                return Ok(rol);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener rol", detalle = ex.Message });
            }
        }

        [HttpPost]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Crear([FromBody] clsRoles rol)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(rol.NombreRol))
                {
                    return BadRequest(new { mensaje = "El nombre del rol es obligatorio" });
                }

                if (rol.NombreRol.Length < 3)
                {
                    return BadRequest(new { mensaje = "El nombre del rol debe tener al menos 3 caracteres" });
                }

                DalRoles dal = new DalRoles();
                rol.FechaCreacion = DateTime.Now;
                int crear = dal.Crear(rol);

                if (crear == -1)
                {
                    return BadRequest(new { mensaje = "Ya existe un rol con ese nombre" });
                }

                if (crear > 0)
                {
                    // Registrar en bitácora
                    BitacoraHelper.Registrar(HttpContext, $"Creó rol: {rol.NombreRol}", "Roles");
                    return Ok(new { mensaje = "Rol creado correctamente", idRol = crear });
                }
                else
                {
                    return BadRequest(new { mensaje = "No se pudo crear el rol" });
                }
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al crear rol", detalle = e.Message });

            }
        }

        [HttpPut("{id}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Edit(int id, [FromBody] clsRoles rol)
        {
            try
            {
                if (id != rol.IdRol)
                {
                    return BadRequest(new { mensaje = "El ID no coincide" });
                }

                // Validaciones
                if (string.IsNullOrWhiteSpace(rol.NombreRol))
                {
                    return BadRequest(new { mensaje = "El nombre del rol es obligatorio" });
                }

                DalRoles dal = new DalRoles();
                rol.FechaCreacion = DateTime.Now;
                int resultado = dal.Editar(rol);

                if (resultado == -1)
                {
                    return BadRequest(new { mensaje = "Ya existe un rol con ese nombre" });
                }

                if (resultado > 0)
                {
                    BitacoraHelper.Registrar(HttpContext, $"Editó rol ID: {id}", "Roles");
                    return Ok(new { mensaje = "Rol actualizado correctamente" });
                }
                else
                {
                    return NotFound(new { mensaje = "Rol no encontrado" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al editar rol", detalle = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Delete(int id)
        {
            try
            {
                DalRoles dal = new DalRoles();
                int Eliminar = dal.Eliminar(id);

                if (Eliminar == -1)
                {
                    return BadRequest(new { mensaje = "No se puede eliminar el rol porque tiene usuarios asignados" });
                }

                //Considerar
                if (Eliminar == -2)
                {
                    return BadRequest(new { mensaje = "No se puede eliminar un rol del sistema (Administrador, Coordinador, Docente)" });
                }

                if (Eliminar > 0)
                {
                    clsRoles clsRoles = new clsRoles();
                    BitacoraHelper.Registrar(HttpContext, $"Eliminó rol ID: {id}", "Roles");
                    return Ok(new { mensaje = "Rol eliminado correctamente" });
                }
                else
                {
                    return NotFound(new { mensaje = "Rol no encontrado" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al eliminar rol", detalle = ex.Message });
            }
        }
    }
}
