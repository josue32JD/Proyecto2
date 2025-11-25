using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Proyecto_1.DAL;
using Proyecto2Api.DAL;
using Proyecto2Api.Models;
using Proyecto2Api.Utilidades;
using System.Reflection;

namespace Proyecto2Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudiantesApiController : ControllerBase
    {
        [HttpGet("Index")]
        //[Authorize(Roles = "Administrador, Cordinador, Docente")]
        public IActionResult Index()
        {
            try
            {
                DalEstudientes dal = new DalEstudientes();
                List<clsEstudientes> lista = dal.IndexEstudiantes("listar");
                return Ok(lista);
            }
            catch(Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al obtener estudiantes", detalle = e.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult Details(int id)
        {
            try
            {
                DalEstudientes dal = new DalEstudientes();

                clsEstudientes estudiante = dal.BuscarPorID(id);

                if (estudiante == null)
                {
                    return BadRequest (new { mensaje = "No se encontro la ID" });
                }

                List<clsCursoMatriculadoV> cursos = dal.ObtenerCursosEstudiante(id);

                clsDetallesEstudiante viewModel = new clsDetallesEstudiante
                {
                    IdEstudiante = estudiante.IdEstudiante,
                    Identificacion = estudiante.Identificacion,
                    Nombre = estudiante.Nombre,
                    Apellidos = estudiante.Apellidos,
                    FechaNacimiento = estudiante.FechaNacimiento,
                    Provincia = estudiante.Provincia,
                    Canton = estudiante.Canton,
                    Distrito = estudiante.Distrito,
                    Email = estudiante.Email,
                    Activo = estudiante.Activo,
                    CursosMatriculados = cursos
                };
                return Ok(viewModel);

            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al obtener destalles del estudiante", detalle = e.Message });
            }
        }

        [HttpGet("Crear")]
        public IActionResult Crear()
        {
            try
            {
                var cuatris = DropDownCuatris();
                var cursos = DropDownCursos();

                return Ok(new { cuatris, cursos });
            }
            catch(Exception e)
            {
                return StatusCode(500, new { success = false, mensaje = "Error al cargar los combos", detalle = e.Message });
            }
        }

        [HttpPost]
        //[Authorize(Roles = "Administrador,Coordinador")]
        public IActionResult Create([FromBody] SolicitudCrearEstudiante estudiente)
        {
            try
            {
                DalEstudientes dalEst = new DalEstudientes();

                // Validaciones

                // Verifica si la identificación ya está registrada
                if (dalEst.ValidarIdentificacionDuplicada(estudiente.estudiante.Identificacion) == -1)
                {
                    return BadRequest(new { mensaje = "Identificación repetida, ingrese otra" });
                }

                // Valida la longitud de la identificación (9 dígitos exactos)
                if (estudiente.estudiante.Identificacion.Length != 9)
                {
                    return BadRequest(new { mensaje = "La identificación debe tener exactamente 9 dígitos" });
                }

                // Verifica si el correo ya existe en la base de datos
                if (dalEst.ValidarCorreoDuplicado(estudiente.estudiante.Email) == -1)
                {
                    return BadRequest(new { mensaje = "Correo ya registrado, ingrese otro" });
                }

                // --- Creación del estudiante ---

                // Inserta el estudiante en la base de datos y obtiene su ID generado
                int idEstudiante = dalEst.CrearEstudiante(estudiente.estudiante);

                if (idEstudiante > 0)
                {
                    BitacoraHelper.Registrar(HttpContext, $"Creó estudiante: {estudiente.estudiante.Nombre} {estudiente.estudiante.Apellidos}","Estudiantes");
                }

                // --- Asociación de cursos con cuatrimestres ---
                DalCursosCuatrimestres dalCursoCuatri = new DalCursosCuatrimestres();
                DalMatricula dalMat = new DalMatricula();

                // Recorrer todos los cursos seleccionados
                foreach (var idCurso in estudiente.idCursos)
                {
                    clsCursosCuatrimestrescs cursoCuatri = new clsCursosCuatrimestrescs
                    {
                        // Crea el objeto curso-cuatrimestre
                        IdCurso = idCurso,
                        IdCuatrimestre = estudiente.estudiante.IdCuatrimestre
                    };

                    // Crear y devuekve el id creado CursoCuatrimestre
                    int idCursoCuatri = dalCursoCuatri.CrearCursoCuatri(cursoCuatri);

                    if (idCursoCuatri <= 0)
                    {
                        return BadRequest(new { mensaje = "Error al asociar curso y cuatrimestre." });
                    }

                    // Crear matrícula
                    clsMatricula matricula = new clsMatricula
                    {
                        IdEstudiante = idEstudiante,
                        IdCursoCuatrimestre = idCursoCuatri,
                        FechaMatricula = DateTime.Now
                    };

                    // Inserta la matrícula en la base de datos
                    int crearMatricula = dalMat.CrearMatricula(matricula);
                    if (crearMatricula <= 0)
                    {
                        return BadRequest(new { mensaje = "Error al crear la matrícula." });
                    }
                }

                return Ok(new { mensaje = "Estudiante registrado correctamente con todos los cursos seleccionados." });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al crear estudiantes", detalle = e.Message });
            }
        }

        [HttpPost("validar-usuario")]
        [Authorize(Roles = "Administrador,Coordinador")]
        public IActionResult ValidarIdentificacion([FromBody] ValidarIdentificacion validar)
        {
            DalEstudientes dal = new DalEstudientes();
            string usuario = validar.Identificacion;
            int resultado = dal.ValidarIdentificacionDuplicada(usuario);

            bool estaDisponible = resultado != -1;
            return Ok(new { disponible = estaDisponible });
        }

        [HttpPost("validar-correo")]
        //[Authorize(Roles = "Administrador,Coordinador")]
        public IActionResult ValidarCorreo([FromBody] ValidarCorreo validar)
        {
            DalEstudientes dal = new DalEstudientes();
            string correo = validar.Correo;
            int resultado = dal.ValidarCorreoDuplicado(correo);

            bool estaDisponible = resultado != -1;
            return Ok(new { disponible = estaDisponible});
        }

        [HttpGet]
        [Route("DropDownCursos")]
        public IActionResult DropDownCursos()
        {
            DalCursos dal = new DalCursos();
            var cursos = dal.DropDownCursos();

            var combo = cursos.Select(c => new
            {
                Value = c.Value,
                Text = c.Text
            }).ToList();

            return Ok(combo);
        }

        [HttpGet]
        [Route("DropDownCuatris")]
        public IActionResult DropDownCuatris()
        {
            List<SelectListItem> combo = new List<SelectListItem>();

            DalCuatri Model = new DalCuatri();

            combo = (from c in Model.DropDownCuatris()
                     select new SelectListItem
                     {
                         Value = c.Value,
                         Text = c.Text

                     }).ToList();
            return Ok(combo);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador,Coordinador")] 
        public IActionResult Edit(int id, [FromBody] clsEstudientes estudiante)
        {
            return Ok();
            // ...
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "Administrador")] 
        public IActionResult Delete(int id)
        {
            return Ok();
            // ...
        }
    }
}
