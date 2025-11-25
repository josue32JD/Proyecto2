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
    public class CuatrimestresApiController : ControllerBase
    {
        [HttpGet]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Index()
        {
            try
            {
                DalCuatri dal = new DalCuatri();
                List<clsCuatrimestres> lista = dal.Index("listar");
                return Ok(lista);
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al mostrar listado", detalle = e.Message });
            }
           
        }

        [HttpGet("{id}")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Datails(int id)
        {
            return Ok();
        }

        [HttpPost]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Create(clsCuatrimestres cuatrimestres)
        {
            try
            {
                DalCuatri dal = new DalCuatri();
                //Resgistra el cuatrimetres
                int crear = dal.CrearCurso(cuatrimestres);

                //Validar si se realiza o no. 
                if (crear > 0)
                {
                    //CORREGIR AQUI NO REGISTRA BITACORA ACA
                    BitacoraHelper.Registrar(HttpContext, $"Creo un cuatrimestre: {cuatrimestres.Nombre}", "Cuatrimestre" );
                    return Ok(new { success = true, mensaje = "Cuatrimestre creado correctamente." });
                }
                else
                {
                    return BadRequest(new { success = false, mensaje = "Error al crear el cuatrimestre." });
                }
            }
            catch (Exception e)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno: " + e.Message });
            }
        }

     
    }
}
