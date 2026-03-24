using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MateriaController : ControllerBase
    {
        private readonly IMateria _serviceMateria;

        public MateriaController(IMateria serviceMateria)
        {
            this._serviceMateria = serviceMateria;
        }

        [HttpPost] //Crea la nueva materia
        public async Task<IActionResult> CrearMateria(DTOMateriaCompleto materia)
        {
            var resul = await _serviceMateria.CrearMateria(materia);
            if (!resul) { return BadRequest(new { info = "No se pudo crear la materia. Verifique que la materia que desea ingresar no exista previamente." }); }
            
            return Ok( new { info = "Se logro crear la materia exitosamente." });
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarMateria(DTOMateriaCompleto materia)
        {
            var resul = await _serviceMateria.EliminarMateria(materia);
            if (resul == null) { return BadRequest(new { info = "No fue posible eliminar la materia. Verifique que la materia exista y que no esté asociada a ningún docente." }); }

            return Ok(new {info = resul });
        }


    }
}
