using Microsoft.AspNetCore.Mvc;
using Proyecto2Api.Models;
using Proyecto2Api.DAL;
using Microsoft.Win32;
using Microsoft.AspNetCore.Authorization;
using System.Data;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Proyecto2Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BitacoraApiController : ControllerBase
    {
        [HttpPost("crear")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Crear([FromBody] clsBitacora bitacora)
        {
            bitacora.FechaHora = DateTime.Now;
            bitacora.DireccionIP = HttpContext.Connection.RemoteIpAddress?.ToString();

            DalBitacora dal = new DalBitacora();
            int crear = dal.Crear(bitacora);

            if (crear > 0)
            {
                return Ok("Bitácora registrada");
            }
            else
            {
                return BadRequest(new { mensaje = "No se pudo registrar" });
            }
        }
        [HttpGet("obtener")]
        //[Authorize(Roles = "Administrador")]
        public IActionResult Obtener([FromQuery] string usuario = null, [FromQuery] string modulo = null, [FromQuery] DateTime? fechaInicio = null, [FromQuery] DateTime? fechaFin = null)
        {
            try
            {
                usuario = string.IsNullOrWhiteSpace(usuario) ? null : usuario.Trim();
                modulo = string.IsNullOrWhiteSpace(modulo) ? null : modulo.Trim();
               

                DalBitacora dal = new DalBitacora();
                var lista = dal.ObtenerRegistros(usuario, modulo, fechaInicio, fechaFin);

                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(new{mensaje = "Error al obtener los registros",error = ex.Message, detalle = ex.InnerException?.Message });
            }
        }
    }
}
