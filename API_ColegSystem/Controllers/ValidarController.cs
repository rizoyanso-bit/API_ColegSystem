using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValidarController : ControllerBase
    {
        private readonly IValidar _service;
        public ValidarController(IValidar service)
        {
            this._service = service;
        }
        [HttpPost("Administrador")]
        public async Task<ActionResult<bool>> ValidarAdministrador(DTOValidarTransferencia adminCredenciales)
        {
            var resul = await _service.ValidarCredencialesAdministrador(adminCredenciales);
            if (!resul)
            {
                return BadRequest("Credenciales incorrectas");
            }
            return Ok(resul);
        }
        [HttpPost("Docente")]
        public async Task<ActionResult<bool>> ValidarDocente(DTOValidarTransferencia docenteCredenciales)
        {
            var resul = await _service.ValidarCredencialesDocente(docenteCredenciales);
            if (!resul)
            {
                return BadRequest("Credenciales incorrectas");
            }
            return Ok(resul);
        }

        [HttpPost("Horario")]

        public async Task<ActionResult> ValidarHorario(IFormFile Horario)
        {

            var resul = await _service.ValidarHorarioExcel(Horario);
            if (resul == null) { return BadRequest("Horario invalido posibles causas : ..."); }

            return Ok(resul);
            
            
        }

    }
}
