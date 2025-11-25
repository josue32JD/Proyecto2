using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Proyecto2Api.DAL;
using Proyecto2Api.Models;
using Proyecto2Api.Utilidades;
using System.Data;

namespace Proyecto2Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocentesCursosApi : ControllerBase
    {
        // Listar todas las asignaciones docente-curso
        [HttpGet]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Index()
        {
            try
            {
                DalDocentesCursos dal = new DalDocentesCursos();
                List<clsDocenteCurso> lista = dal.ListarAsignaciones();
                return Ok(lista);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al listar asignaciones", detalle = e.Message });
            }
        }

        // Obtener asignaciones de un docente específico
        [HttpGet("docente/{idDocente}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult ObtenerAsignacionesDocente(int idDocente)
        {
            try
            {
                DalDocentesCursos dal = new DalDocentesCursos();
                var asignaciones = dal.ObtenerAsignacionesDocente(idDocente);
                return Ok(asignaciones);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al obtener asignaciones", detalle = e.Message });
            }
        }

        // Obtener cursos disponibles por cuatrimestre
        [HttpGet("cursos-cuatrimestre/{idCuatrimestre}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult ObtenerCursosPorCuatrimestre(int idCuatrimestre)
        {
            try
            {
                DalDocentesCursos dal = new DalDocentesCursos();
                var cursos = dal.ObtenerCursosPorCuatrimestre(idCuatrimestre);
                return Ok(cursos);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al obtener cursos", detalle = e.Message });
            }
        }

        // Asignar docente a curso
        [HttpPost]
        //[Authorize(Roles = "Administrador")]
        public IActionResult AsignarDocente([FromBody] SolicitudAsignarDocente solicitud)
        {
            try
            {
                // Validaciones
                if (solicitud.IdDocente <= 0 || solicitud.IdCursoCuatrimestre <= 0)
                {
                    return BadRequest(new { mensaje = "Datos inválidos" });
                }

                DalDocentesCursos dal = new DalDocentesCursos();

                // Obtener ID del administrador actual
                int idAdmin = AutenticacionHelper.ObtenerIdDocenteActual(HttpContext);

                int resultado = dal.AsignarDocente(
                    solicitud.IdDocente,
                    solicitud.IdCursoCuatrimestre,
                    solicitud.Horario,
                    idAdmin
                );

                if (resultado > 0)
                {
                    BitacoraHelper.Registrar(HttpContext,
                        $"Asignó docente ID:{solicitud.IdDocente} al curso-cuatrimestre ID:{solicitud.IdCursoCuatrimestre}",
                        "Asignación Docentes-Cursos");
                    return Ok(new { mensaje = "Docente asignado exitosamente al curso" });
                }
                else
                {
                    return BadRequest(new { mensaje = "No se pudo asignar el docente" });
                }
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al asignar docente", detalle = e.Message });
            }
        }

        // Quitar docente de curso (desactivar asignación)
        [HttpDelete("{idDocenteCurso}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult QuitarDocente(int idDocenteCurso)
        {
            try
            {
                DalDocentesCursos dal = new DalDocentesCursos();
                int resultado = dal.QuitarDocente(idDocenteCurso);

                if (resultado > 0)
                {
                    BitacoraHelper.Registrar(HttpContext,
                        $"Quitó asignación de docente-curso ID:{idDocenteCurso}",
                        "Asignación Docentes-Cursos");
                    return Ok(new { mensaje = "Asignación eliminada exitosamente" });
                }
                else
                {
                    return BadRequest(new { mensaje = "No se pudo eliminar la asignación" });
                }
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al eliminar asignación", detalle = e.Message });
            }
        }
    }
}
