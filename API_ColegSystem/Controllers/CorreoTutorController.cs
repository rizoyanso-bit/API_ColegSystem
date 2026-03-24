using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CorreoTutorController : ControllerBase
    {
        private readonly ICorreoTutor _ServiceCorreoTutor;

        public CorreoTutorController(ICorreoTutor serviceCorreoTutor)
        {
            this._ServiceCorreoTutor = serviceCorreoTutor;
        }

        [HttpPatch("{NombreEstudiante}")]
        public async Task<IActionResult> ModificarTutor(DTOCorreoTutorCompleto Tutor, string NombreEstudiante)
        {
            var resul = await _ServiceCorreoTutor.ModificaCorreoTutor(Tutor, NombreEstudiante);
            if(!resul) { return BadRequest(new {info = "No se logro modificar el Tutor." }); }
            return Ok(new {info = "Se modifico el tutor exitosamente." });
        }

    }
}
