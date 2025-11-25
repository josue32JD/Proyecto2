using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Proyecto2Api.DAL;
using Proyecto2Api.Models;
using System.Data;

namespace Proyecto2Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstadisticasApiController : ControllerBase
    {
        [HttpGet]
        //[Authorize(Roles = "Administrador, Cordinador")]
        public IActionResult Index()
        {
            ObtenerCombos();
            return Ok();
        }

        [HttpGet("{id}")]
        public IActionResult Details (int id)
        {
            return Ok();
        }

        [HttpPost("Consultar")]
        //[Authorize(Roles = "Administrador, Cordinador")]
        public IActionResult ObtenerEstadisticas([FromBody] FiltrosEstadisticas solicitud)
        {
            try
            {
                // Validar que llegaron los datos
                if (solicitud == null)
                {
                    return BadRequest(new { mensaje = "Datos requeridos" });
                }

                // Validaciones
                if (solicitud.IdCuatrimestre <= 0)
                {
                    return BadRequest(new { mensaje = "Debe seleccionar un cuatrimestre" });
                }

                if (solicitud.IdCurso <= 0)
                {
                    return BadRequest(new { mensaje = "Debe seleccionar un curso" });
                }

                DalEstadisticas dalEst = new DalEstadisticas();
                // Se obtienen las estadísticas del curso y cuatrimestre seleccionados
                var estadisticas = dalEst.ObtenerEstadisticas(solicitud.IdCuatrimestre, solicitud.IdCurso);

                // Se devuelve la información en formato JSON para el cliente (AJAX)
                return Ok(estadisticas);
            }
            catch (Exception e)
            {
                // Si ocurre un error, se devuelve el mensaje correspondiente
                return StatusCode(500, new { success = false, mensaje = "Error: " + e.Message });
            }
        }

        [HttpGet("ObtenerCombos")]
        //[Authorize(Roles = "Administrador, Cordinador")]
        public IActionResult ObtenerCombos()
        {
            try
            {
                // Obtener cuatrimestres
                DalCuatri dalCuatri = new DalCuatri();
                var cuatrimestres = dalCuatri.DropDownCuatris();

                // Obtener cursos
                DalCursos dalCursos = new DalCursos();
                var cursos = dalCursos.DropDownCursos();

                // Retornar ambos combos
                return Ok(new
                {
                    cuatrimestres = cuatrimestres.Select(c => new
                    {
                        value = c.Value,
                        text = c.Text
                    }),
                    cursos = cursos.Select(c => new
                    {
                        value = c.Value,
                        text = c.Text
                    })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al cargar combos", detalle = ex.Message });
            }
        }
    }


}
