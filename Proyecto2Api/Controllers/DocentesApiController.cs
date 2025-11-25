using Microsoft.AspNetCore.Mvc;
using Proyecto2Api.DAL;
using Proyecto2Api.Models;
using Proyecto2Api.Utilidades;

namespace Proyecto2Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocentesApiController : ControllerBase
    {
        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                DalDocentes dal = new DalDocentes();
                List<clsDocente> lista = dal.IndexDocentes("listar");
                return Ok(lista);

            }catch(Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al obtener docentes", detalle = e.Message});
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] clsDocente models)
        {
            try
            {
                if (models == null)
                {
                    return BadRequest(new { mensaje = "Datos del docente requeridos" });
                }

                DalDocentes dal = new DalDocentes();
                int validarUsusario = dal.validarUsuario(models.Usuario);

                if (validarUsusario == -1)
                {
                    return BadRequest(new { mensaje = "El usuario ya existe " });
                }

                int validarCorreo = dal.validarCorreo(models.Email);

                if (validarCorreo == -1)
                {
                    return BadRequest(new { mensaje = "El correo ya existe" });
                }

                int crear = dal.CrearDocente(models);

                if (crear > 0)
                {
                    BitacoraHelper.Registrar(HttpContext, $"Creo usuario: {models.Nombre} {models.Apellidos}", "Docentes");
                    return Ok(new { mensaje = "Docente Creado correctamente", usuario = models.Usuario });
                }
                else
                {
                    return BadRequest(new { mensaje = "Error al crear el docente" });
                }
            }
            catch(Exception e)
            {
                return StatusCode(500, new {mensaje = "Error interno", detalle = e.Message });
            }
        }

        [HttpPost("validar-usuario")]
        public IActionResult ValidarUsuario([FromBody] ValidarIdentificacion validar)
        {
            try
            {
                DalDocentes dal = new DalDocentes();
                string usuario = validar.Identificacion;
                int resultado = dal.validarUsuario(usuario);
                bool estaDisponible = resultado != -1;
                return Ok(new { disponible = estaDisponible });
            }
            catch (Exception error)
            {
                return StatusCode(500, new { mensaje = error.Message });
            }
        }

        [HttpPost("validar-correo")]
        public IActionResult ValidarCorreo([FromBody] ValidarCorreo validar)
        {
            try
            {
                DalDocentes dal = new DalDocentes();
                string correo = validar.Correo;
                int resultado = dal.validarCorreo(correo);
                bool estaDisponible = resultado != -1;
                return Ok(new { disponible = estaDisponible });
            }
            catch (Exception error)
            {
                return StatusCode(500, new { mensaje = error.Message });
            }
        }
    }
}
