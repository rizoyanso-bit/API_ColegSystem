using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiasController : ControllerBase
    {
        private readonly IDias _ServiceDias;

        public DiasController(IDias dias)
        {
            this._ServiceDias = dias;
        }

        [HttpGet]
        public async Task<ActionResult<List<DTODiasCompleto>>> ObtenerDias()
        {
            var Dias = await _ServiceDias.ObtenerDias();
            if (Dias == null) { return NotFound(new { info = "No se encontro dia" }); }

            return Ok(Dias);
        }

        [HttpPatch]
        public async Task<IActionResult> ModificarDias(List<DTODiasCompleto> Dias)
        {
            var resul = await _ServiceDias.ModficarDias(Dias);
            if (!resul) {  return BadRequest(new {info = "No se logro modificar ningun dia" }); }

            return Ok(new { info = "Se modificaron los dias con exito" });
        }
    }
}
