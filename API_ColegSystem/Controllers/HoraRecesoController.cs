using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HoraRecesoController : ControllerBase
    {
        private readonly IHoraReceso _serviceReceso;

        public HoraRecesoController(IHoraReceso serviceReceso)
        {
            this._serviceReceso = serviceReceso;
        }

        [HttpGet("/api/HoraReceso/{Turno}")]
        public async Task<ActionResult<DTOHorarioRecesoTransferencia>> ObtenerRecesoPorTurno(string Turno)
        {
            var resul = await _serviceReceso.ObtenerReceso(Turno);
            if (resul == null) { return NotFound(new { info = "No se encontro hora de receso" }); }

            return (resul);

        }

        [HttpPatch]
        public async Task<IActionResult> ModificarReceso(DTOHorarioRecesoTransferencia Receso)
        {
            var resul = await _serviceReceso.ModificarReceso(Receso);
            if (!resul) { return NotFound(new { info = "No se encontro el receso" }); }

            return Ok(new {info = "Se modifico el receso del turno "+Receso.Turno });
        }
    }
}
