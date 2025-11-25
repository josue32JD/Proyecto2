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
    public class EvaluacionesApiController : ControllerBase
    {

        [HttpGet("Index")]
        public IActionResult Index()
        {
            return Ok();
        }

        [HttpGet("{id}")]
        public IActionResult Details(int id)
        {
            return Ok();
        }

        [HttpGet("Buscar")]
        //[Authorize(Roles = "Administrador, Cordinador, Docente")]
        public IActionResult BuscarEstudiantes (string termino)
        {
            try
            {
                // Si el término está vacío, nulo o tiene menos de 3 caracteres, no realiza la búsqueda.
                if (string.IsNullOrWhiteSpace(termino) || termino.Length < 3)
                {
                    return Ok(new List<object>());
                }

                DalEstudientes dal = new DalEstudientes();

                // Ejecuta la búsqueda de estudiantes según el término recibido.
                var estudiantes = dal.BuscadorEstudiantes(termino);

                // Proyecta la lista de estudiantes para devolver solo los campos necesarios al cliente.
                var resultado = estudiantes.Select(e => new
                {
                    IdEstudiante = e.IdEstudiante,
                    Identificacion = e.Identificacion,
                    Nombre = e.Nombre,
                    Apellidos = e.Apellidos,
                    Email = e.Email,
                }).ToList();

               
                return Ok(resultado);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al buscar", detalle = e.Message });
            }
        }

        [HttpGet("Create/{idEstudiante}")]
        //[Authorize(Roles = "Administrador, Cordinador, Docente")]
        public IActionResult Create(int idEstudiante)
        {
            try
            {
                // Se obtiene la información del estudiante y sus cursos asociados
                DalEstudientes dalEst = new DalEstudientes();
                var estudiante = dalEst.BuscarPorID(idEstudiante);

                if (estudiante == null)
                {
                    return NotFound(new { mensaje = "No se encontró el estudiante con ese ID." });
                }

                // Obtiene los cursos matriculados del estudiante
                var cursos = dalEst.ObtenerCursosEstudiante(idEstudiante);

                if (cursos == null || cursos.Count == 0)
                {
                    return BadRequest(new { mensaje = "El estudiante no tiene cursos asociados." });
                }

                // Devuelve la información necesaria al frontend
                return Ok(new { estudiante = new { estudiante.IdEstudiante, estudiante.Nombre, estudiante.Apellidos}, cursos });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al cargar datos para crear evaluación.", detalle = e.Message });
            }
        }

        [HttpPost("Crear")]
        //[Authorize(Roles = "Administrador, Cordinador, Docente")]
        public IActionResult Crear(clsEvaluaciones evaluaciones)
        {
            try
            {
                // Validaciones generales 
                if (evaluaciones.IdMatricula <= 0)
                {
                    return BadRequest(new { mensaje = "Debe seleccionar un curso válido." });
                }
                    
                if (evaluaciones.Nota < 0 || evaluaciones.Nota > 10)
                {
                    return BadRequest(new { mensaje = "La nota debe estar entre 0 y 10." });
                }
                   
                if (!string.IsNullOrEmpty(evaluaciones.Observaciones) && evaluaciones.Observaciones.Length > 500)
                {
                    return BadRequest(new { mensaje = "Las observaciones no pueden exceder 500 caracteres." });
                }
                   
                if (!string.IsNullOrEmpty(evaluaciones.TipoParticipacion))
                {
                    var tiposValidos = new[] { "Alta", "Media", "Baja" };
                    if (!tiposValidos.Contains(evaluaciones.TipoParticipacion))
                    {
                        return BadRequest(new { mensaje = "Tipo de participación no válido." });
                    }    
                }

                DalEvaluaciones dalEval = new DalEvaluaciones();

                // Verifica si ya existe una evaluación para esa matrícula
                if (dalEval.ExisteEvaluacion(evaluaciones.IdMatricula))
                {
                    return BadRequest(new { mensaje = "Ya existe una evaluación para este estudiante en este curso." });
                }
                    
                // Verifica que la matrícula pertenezca al estudiante
                var buscar = dalEval.buscarMatriculaDEstudiante(evaluaciones.IdMatricula, evaluaciones.IdEstudiante);

                if (buscar == null || buscar.IdEstudiante == 0 || buscar.IdMatricula == 0)
                {
                    return BadRequest(new { mensaje = "La matrícula no es válida para este estudiante." });
                }

                // Calcular estado automáticamente según la nota
                evaluaciones.Estado = evaluaciones.Nota >= 7 ? "Aprobado" : "Reprobado";
                evaluaciones.FechaEvaluacion = DateTime.Now;
                evaluaciones.FechaModificacion = null;

                // Guardar evaluación
                int resultado = dalEval.CrearEvaluacion(evaluaciones);

                if (resultado > 0)
                {
                    BitacoraHelper.Registrar(HttpContext, $"Creo evaluacion para: {evaluaciones.IdMatricula}", "Evaluaciones");

                    return Ok(new { mensaje = $"Evaluación registrada correctamente. Estado: {evaluaciones.Estado}", idEvaluacion = resultado,
                        evaluacion = new
                        {
                            nota = evaluaciones.Nota,
                            estado = evaluaciones.Estado,
                            tipoParticipacion = evaluaciones.TipoParticipacion
                        }
                    });
                }
                else
                {
                    return BadRequest(new { mensaje = "Error al guardar la evaluación." });
                }
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error interno al crear la evaluación.", detalle = e.Message });
            }
        }

        [HttpGet("Edit/{id}")]
        //[Authorize(Roles = "Administrador, Cordinador, Docente")]
        public IActionResult Edit(int id)
        {
            try
            {
                DalEvaluaciones dalEval = new DalEvaluaciones();
                var evaluacion = dalEval.buacarEvaluacionID(id);

                if (evaluacion == null || evaluacion.IdEvaluacion == 0)
                {
                    return NotFound(new { mensaje = "Evaluación no encontrada." });
                }
                  

                DalEstudientes dalEst = new DalEstudientes();
                var estudiante = dalEst.BuscarPorID(evaluacion.IdEstudiante);

                if (estudiante == null)
                {
                    return NotFound(new { mensaje = "Información del estudiante no encontrada." });
                }
                  
                var cursos = dalEst.ObtenerCursosEstudiante(evaluacion.IdEstudiante);

                return Ok(new { evaluacion, estudiante = new { estudiante.IdEstudiante, estudiante.Nombre, estudiante.Apellidos }, cursos });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al cargar los datos de la evaluación.", detalle = e.Message });
            }
        }

        // PUT: api/Evaluaciones/Edit/5
        [HttpPut("Edit/{id}")]
        //[Authorize(Roles = "Administrador, Cordinador, Docente")]
        public IActionResult Editar(int id, [FromBody] clsEvaluaciones evaluaciones)
        {
            try
            {
                if (id != evaluaciones.IdEvaluacion)
                {
                    return BadRequest(new { mensaje = "El ID proporcionado no coincide con la evaluación." });
                }


                DalEvaluaciones dalEval = new DalEvaluaciones();

                // Validaciones generales
                if (evaluaciones.IdMatricula <= 0)
                {
                    return BadRequest(new { mensaje = "Debe seleccionar un curso válido." });
                }


                if (evaluaciones.Nota < 0 || evaluaciones.Nota > 10)
                {
                    return BadRequest(new { mensaje = "La nota debe estar entre 0 y 10." });
                }


                if (!string.IsNullOrEmpty(evaluaciones.Observaciones) && evaluaciones.Observaciones.Length > 500)
                {
                    return BadRequest(new { mensaje = "Las observaciones no pueden exceder 500 caracteres." });
                }


                if (!string.IsNullOrEmpty(evaluaciones.TipoParticipacion))
                {
                    var tiposValidos = new[] { "Alta", "Media", "Baja" };
                    if (!tiposValidos.Contains(evaluaciones.TipoParticipacion))
                    {
                        return BadRequest(new { mensaje = "Tipo de participación no válido." });
                    }

                }

                // Validar que la evaluación exista
                if (!dalEval.ExisteEvaluacion(evaluaciones.IdMatricula))
                {
                    return BadRequest(new { mensaje = "No existe una evaluación registrada para este curso." });
                }
                    

                // Validar relación entre matrícula y estudiante
                var buscar = dalEval.buscarMatriculaDEstudiante(evaluaciones.IdMatricula, evaluaciones.IdEstudiante);

                if (buscar == null || buscar.IdEstudiante == 0 || buscar.IdMatricula == 0)
                {
                    return BadRequest(new { mensaje = "La matrícula no es válida para este estudiante." });
                }
                   
                // Actualizar campos antes de guardar cambios
                evaluaciones.IdMatricula = buscar.IdMatricula;
                evaluaciones.IdEstudiante = buscar.IdEstudiante;
                evaluaciones.Estado = evaluaciones.Nota >= 7 ? "Aprobado" : "Reprobado";
                evaluaciones.FechaEvaluacion = buscar.FechaMatricula;
                evaluaciones.FechaModificacion = DateTime.Now;

                // Guardar cambios
                int resultado = dalEval.EditarEvaluacion(evaluaciones);

                if (resultado > 0)
                {
                    BitacoraHelper.Registrar(HttpContext, $"Edito la evaluacion de: {evaluaciones.IdMatricula}", "Evaluaciones");

                    return Ok(new { mensaje = $"Evaluación actualizada correctamente. Estado: {evaluaciones.Estado}",
                        evaluacion = new
                        {
                            idEvaluacion = evaluaciones.IdEvaluacion,
                            idEstudiante = evaluaciones.IdEstudiante,
                            nota = evaluaciones.Nota,
                            estado = evaluaciones.Estado,
                            tipoParticipacion = evaluaciones.TipoParticipacion
                        }
                    });
                }
                else
                {
                    return BadRequest(new { success = false, mensaje = "No se pudo actualizar la evaluación." });
                }
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error interno al editar la evaluación.", detalle = e.Message });
            }
        }

        // Obtener historial académico completo de un estudiante
        [HttpGet("historial/{idEstudiante}")]
        //[Authorize(Roles = "Administrador,Coordinador,Docente")]
        public IActionResult ObtenerHistorialEstudiante(int idEstudiante)
        {
            try
            {
                DalEvaluaciones dal = new DalEvaluaciones();
                var historial = dal.ObtenerHistorialEstudiante(idEstudiante);
                return Ok(historial);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al obtener historial académico", detalle = e.Message });
            }
        }
    }
}

