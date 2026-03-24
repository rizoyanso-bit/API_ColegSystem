using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Threading.Tasks;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModuloController : ControllerBase
    {
        private readonly IModulo _ServiceModulo;

        public ModuloController(IModulo serviceModulo)
        {
            this._ServiceModulo = serviceModulo;
        }

        [HttpGet] //Obtiene el modulo
        public async Task<ActionResult<DTOModuloCompleto>> ObtenerModulo()
        {
            var modulo = await _ServiceModulo.ObtenerModulo();
            if (modulo == null) { return NotFound(new { info = "No se encontro modulo" }); }

            return Ok(modulo);
        }

        [HttpPatch] //Modifica el modulo
        public async Task<IActionResult> ModificarModulo(DTOModuloCompleto modulo)
        {
            var resul = await _ServiceModulo.ModificarModulo(modulo);
            if (!resul) {  return BadRequest(new{ info = "No se logro modificar, no se permiten campos vacios" }); }

            return Ok(new {info = "Se logro actualizar" });
        }

    }
}
