using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HorarioColegioController : ControllerBase
    {
        private readonly IHorarioColegio _ServiceHorario;

        public HorarioColegioController(IHorarioColegio _Horario)
        {
            this._ServiceHorario = _Horario;
        }

        [HttpGet("Todos")] //Obtiene todos los horarios
        public async Task<ActionResult<List<DTOColegioHorarioCompleto>>> ObtenerTodosLosHorarios()
        {
            var resul = await _ServiceHorario.ObtenerTodosHorario();
            if (resul == null || resul.Count < 1) { return NotFound(new { info = "No se encontro Horario de colegios" }); }

            return Ok(resul);
        }

        [HttpGet("/api/HorarioColegio/{Turno}")] //Horario por turno
        public async Task<ActionResult<DTOColegioHorarioCompleto>> ObtenerHorario(string Turno)
        {
            var resul = await _ServiceHorario.ObtenerHorario(Turno);
            if(resul == null ) { return NotFound(new { info = "No se encontro Horario de colegios" }); }

            return Ok(resul);
        }

        [HttpPatch] //Modifica el horario
        public async Task<IActionResult> ModificarHorario(DTOColegioHorarioCompleto horario)
        {
            var resul = await _ServiceHorario.ModificarHoraColegio(horario);
            if(!resul) { return NotFound(new { info = "No se encontro Horario de colegios" }); }

            return Ok(new { info = "Se modifico el horario" });
        }

    }
}
