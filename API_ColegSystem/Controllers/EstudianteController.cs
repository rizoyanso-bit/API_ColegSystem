using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudianteController : ControllerBase
    {
        private readonly IEstudiante _ServiceEstudiante;

        public EstudianteController(IEstudiante estudiante)
        {
            this._ServiceEstudiante = estudiante;
        }

        [HttpGet("{nombre}")]
        public async Task<ActionResult<DTOEstudianteCompleto>> ObtenerEstudiante(string nombre)
        {
            var resul = await _ServiceEstudiante.ObtenerEstudiante(nombre);
            if (resul == null) { return BadRequest(new { info = "No se encontro el estudiante, el nombre es incorrecto o no existe." }); }

            return Ok(resul);
        }

        [HttpPost]
        public async Task<IActionResult> CrearEstudiante(DTOEstudianteCompleto estudiante)
        {
            var resul = await _ServiceEstudiante.CrearEstudiante(estudiante);
            if(!resul) { return BadRequest(new {info = "No se logro crear los es" }); }
            return Ok(new { info = "Se creo exitosamente el estudiante" });
        }

        [HttpDelete("{Nombre}")]
        public async Task<IActionResult> EliminarEstudiante(string Nombre)
        {
            var resul = await _ServiceEstudiante.EliminarEstudiante(Nombre);
            if (!resul) {return BadRequest(new {info= "No se logro eliminar el estudiante asegurece que exista el estudiante." }); }

            return Ok(new { info = $"Se elimino el estudiante {Nombre} exitosamente" });
        }

        [HttpPatch("{NombreEstudiante}")]
        public async Task<IActionResult> ModificarEstudiante(DTOEstudianteTransferencia Estudiante, string NombreEstudiante)
        {
            var resul = await _ServiceEstudiante.ModificarEstudiante(Estudiante, NombreEstudiante);
            if (!resul) { return BadRequest(new { info = "No se logro modificar el estudiante." }); }

            return Ok(new { info = "Se modifico exitosamente" });
        }
    }
}
