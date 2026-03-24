using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Modificar;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Colegio_NivelAcademicoController : ControllerBase
    {
        private IColegio_NivelAcademico _ColegNiv;

        public Colegio_NivelAcademicoController(IColegio_NivelAcademico colegio_NivelAcademico)
        {
            this._ColegNiv = colegio_NivelAcademico;
        }

        //Obtiene todos los niveles academicos
        [HttpGet]
        public async Task<ActionResult> ObtenerNivelesAcademicos()
        {
            var Niveles = await _ColegNiv.ObtenerNivelesAcademicos();
            return Ok(Niveles);
        }

        //Agrega niveles academicos
        [HttpPost("/api/Colegio_NivelAcademico/{Colegio}")]

        public async Task<ActionResult<string>> AgregarNivelAcademico(DTOColegio_NivelAcademicoMod nivelesAgregar, string Colegio)
        {
            var resul = await _ColegNiv.AgregarNivelAcademico(nivelesAgregar, Colegio);
            if (resul == null) { return BadRequest("No se logro agregar el nivel academico. Revise si no esta enviando un nivel academico ya existente o el colegio no existe"); }
            return Ok(resul);
        }

        //Elimina niveles academicos
        [HttpDelete("/api/Colegio_NivelAcademico/{Colegio}")]

        public async Task<ActionResult<string>> EliminarNivelAcademico(DTOColegio_NivelAcademicoMod nivelEliminar, string Colegio)
        {
            var resul = await _ColegNiv.EliminarNivelAcademico(nivelEliminar, Colegio);
            if (resul == null) { return BadRequest("No se puede eliminar el nivel académico seleccionado. Esto puede deberse a una de las siguientes razones:" +
                "\r\n\r\nEl nivel académico aún tiene grupos activos. Elimine todos los grupos asociados antes de continuar." +
                "\r\n\r\nLos datos enviados son incorrectos o incompletos.\r\n\r\nEl nivel académico no existe en el registro del colegio."); }

            return Ok(resul);
        }

    }
}
