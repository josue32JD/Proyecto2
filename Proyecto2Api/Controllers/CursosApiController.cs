using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Proyecto2Api.Models;
using Proyecto2Api.DAL;
using Proyecto2Api.Utilidades;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using System.Data;

namespace Proyecto2Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursosApiController : ControllerBase
    {
        [HttpGet]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Index()
        {
            try 
            {
                DalCursos dal = new DalCursos();
                List<clsCurso> lista = dal.IndexCurso("listar");
                return Ok(lista);
            }
            catch(Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al mostrar cursos", detalles = e.Message });
            }
        }

        [HttpGet("{id}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Details(int id)
        {
            try
            {
                DalCursos dal = new DalCursos();

                var mostrar = dal.buacarCursoID(id);

                if (mostrar == null)
                {
                    return NotFound(new { mensaje = "No hay datos" });
                }

                return Ok(mostrar);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mnsaje = "Error al mostrar datos", detalle = e.Message });
            }
        }

        [HttpPost]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Create([FromBody] SolicitudCrearCurso solicitud)
        {
            try
            {
                // Validar que haya al menos un cuatrimestre
                if (solicitud.IdsCuatrimestres == null || solicitud.IdsCuatrimestres.Count == 0)
                {
                    return BadRequest(new { mensaje = "Debe seleccionar al menos un cuatrimestre" });
                }

                // 1. Crear el curso y obtener su ID
                DalCursos dal = new DalCursos();
                clsCurso curso = new clsCurso
                {
                    Nombre = solicitud.Nombre,
                    Descripcion = solicitud.Descripcion,
                    Codigo = solicitud.Codigo,
                    Creditos = solicitud.Creditos.ToString(),
                    Activo = solicitud.Activo
                };

                int idCurso = dal.CrearCursoYObtenerID(curso);

                if (idCurso <= 0)
                {
                    return BadRequest(new { mensaje = "Error al crear el curso" });
                }

                // 2. Asociar el curso con los cuatrimestres seleccionados
                DalCursosCuatrimestres dalCC = new DalCursosCuatrimestres();

                foreach (var idCuatrimestre in solicitud.IdsCuatrimestres)
                {
                    clsCursosCuatrimestrescs cursoCuatri = new clsCursosCuatrimestrescs
                    {
                        IdCurso = idCurso,
                        IdCuatrimestre = idCuatrimestre
                    };

                    int resultado = dalCC.CrearCursoCuatri(cursoCuatri);

                    if (resultado <= 0)
                    {
                        // Si falla, podrías intentar eliminar el curso creado
                        // O simplemente reportar el error
                        return BadRequest(new { mensaje = $"Error al asociar curso con cuatrimestre {idCuatrimestre}" });
                    }
                }

                BitacoraHelper.Registrar(HttpContext,
                    $"Creó curso '{solicitud.Nombre}' (código: {solicitud.Codigo}) y lo asoció a {solicitud.IdsCuatrimestres.Count} cuatrimestre(s)",
                    "Cursos");

                return Ok(new { mensaje = $"Curso creado exitosamente y asociado a {solicitud.IdsCuatrimestres.Count} cuatrimestre(s)" });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al crear el curso", detalle = e.Message });
            }
        }

        [HttpGet("Edit/{id}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Edit(int id)
        {
            try
            {
                DalCursos dal = new DalCursos();

                var mostrar = dal.buacarCursoID(id);

                if (mostrar == null)
                {
                    return NotFound(new { mensaje = "No hay datos" });
                }

                return Ok(mostrar);
            }
            catch(Exception e)
            {
                return StatusCode(500, new { mnsaje = "Error al mostrar datos", detalle = e.Message });
            }
         
        }

        [HttpGet("Completo/{id}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult ObtenerCursoCompleto(int id)
        {
            try
            {
                //  Obtener datos básicos del curso
                DalCursos dal = new DalCursos();
                var curso = dal.buacarCursoID(id);

                if (curso == null)
                    return NotFound(new { mensaje = "Curso no encontrado" });

                // Obtener cuatrimestres asociados
                DalCursosCuatrimestres dalCC = new DalCursosCuatrimestres();
                var cuatrimestres = dalCC.ObtenerCuatrimestresPorCurso(id);

                // Combinar en respuesta
                var respuesta = new
                {
                    curso = new
                    {
                        idCurso = curso.IdCurso,
                        nombre = curso.Nombre,
                        descripcion = curso.Descripcion,
                        activo = curso.Activo,
                        codigo = curso.Codigo,
                        creditos = curso.Creditos
                    },
                    cuatrimestres = cuatrimestres
                };

                return Ok(respuesta);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al obtener curso completo", detalle = e.Message });
            }
        }

        [HttpPut("{id}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Editar (int id, [FromBody] SolicitudEditarCurso solicitud)
        {
            try
            {
                // Validar que haya al menos un cuatrimestre
                if (solicitud.IdsCuatrimestres == null || solicitud.IdsCuatrimestres.Count == 0)
                {
                    return BadRequest(new { mensaje = "Debe seleccionar al menos un cuatrimestre" });
                }

                DalCursos dal = new DalCursos();

                // Convertir a clsCurso
                clsCurso curso = new clsCurso
                {
                    IdCurso = id,
                    Nombre = solicitud.Nombre,
                    Descripcion = solicitud.Descripcion,
                    Codigo = solicitud.Codigo,
                    Creditos = solicitud.Creditos.ToString(),
                    Activo = solicitud.Activo
                };

                int editar = dal.EditarCurso(curso);

                if (editar == -1)
                {
                    return BadRequest(new { mensaje = "No se puede cambiar el código del curso porque tiene estudiantes inscritos" });
                }

                if (editar > 0)
                {
                    // Actualizar las relaciones con cuatrimestres
                    DalCursosCuatrimestres dalCC = new DalCursosCuatrimestres();

                    // Eliminar relaciones existentes
                   int eliminar = dalCC.EliminarPorCurso(id);

                    if (eliminar < 0)
                    {
                        return BadRequest(new { mensaje = "Error al borrar datos" });
                    }

                    // 2. Crear nuevas relaciones
                    foreach (var idCuatrimestre in solicitud.IdsCuatrimestres)
                    {
                        clsCursosCuatrimestrescs cursoCuatri = new clsCursosCuatrimestrescs
                        {
                            IdCurso = id,
                            IdCuatrimestre = idCuatrimestre
                        };
                        dalCC.CrearCursoCuatri(cursoCuatri);
                    }

                    BitacoraHelper.Registrar(HttpContext, $"Editó el curso: {curso.IdCurso} {curso.Nombre}", "Cursos");
                    return Ok(new { mensaje = "Se editó correctamente el curso" });
                }
                else
                {
                    return BadRequest(new { mensaje = "No se logró actualizar el curso" });
                }

            }
            catch(Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al editar", detalle = e.Message });
            }
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Eliminar(int id)
        {
            try
            {
                DalCursos dal = new DalCursos();
                int eliminar = dal.EliminarCurso(id);

                if (eliminar == -1)
                {
                    return BadRequest(new { mensaje = "El curso no existe" });
                }

                if (eliminar == -2)
                {
                    return BadRequest(new { mensaje = "No se puede eliminar el curso porque tiene estudiantes matriculados" });

                }

                if (eliminar == -3)
                {
                    return BadRequest(new { mensaje = "No se puede eliminar el curso porque tiene docentes asignados" });
                }

                if (eliminar > 0)
                {
                    BitacoraHelper.Registrar(HttpContext,$"Eliminó el curso ID:{id}", "Cursos");
                    return Ok(new { mensaje = "Curso eliminado exitosamente" });
                }
                else
                {
                    return BadRequest(new { mensaje = "No se pudo eliminar el curso" });
                }
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al eliminar el curso", detalle = e.Message});
            }
        }
    }
}
