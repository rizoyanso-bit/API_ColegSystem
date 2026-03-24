using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GruposController : ControllerBase
    {
        private readonly IGrupo _serviceGrupo;
        public GruposController(IGrupo serviceGrupo)
        {
            _serviceGrupo = serviceGrupo;
        }

        [HttpPost]
        public async Task<ActionResult<string>> AgregarNuevoGrupos(List<DTOGruposTransferencia> Grupo_agregar)
        {
            var result = await _serviceGrupo.AgregarNuevoGrupos(Grupo_agregar);
            if (result == null)
            {
                return BadRequest(new { resultado = "No se pudieron agregar los grupos. Es posible que ya existan o que los datos proporcionados sean inválidos." });
            }
            return Ok(new { resultado = result});
        }

        [HttpDelete ("{idGrado}/{nombreGrupo}")]

        public async Task<ActionResult<string>> EliminarGrupo(int idGrado, string nombreGrupo)
        {
            var resul = await _serviceGrupo.EliminarGrupo(idGrado, nombreGrupo);
            if (resul == null) { return BadRequest("No se pudo eliminar el grupo. El grupo no existe o tiene alumnos asociados. Elimine los alumnos antes de continuar."); }

            return resul;
        }

        [HttpDelete("EliminarVarios")]

        public async Task<ActionResult<string>> EliminarGrupo(List<DTOGrupos> GruposEliminar)
        {
            var resul = await _serviceGrupo.EliminarGrupo(GruposEliminar);
            if (resul == null) { return BadRequest("No se pudieron eliminar los grupos. Es posible que no existan o tengan alumnos asociados. Elimine los alumnos antes de continuar."); }

            return resul;
        }

        [HttpPatch]
        public async Task<ActionResult<string>> ActualizarGrupo(List<DTOGruposModificar> GrupoActualizar)
        {
            var resul = await _serviceGrupo.ModificarGrupo(GrupoActualizar);
            if (resul == null) { return BadRequest("No se pudieron actualizar los grupos por una o más de las siguientes razones:\r\n\r\n" +
                "El grupo no existe en la base de datos.\r\n\r\nLos datos proporcionados son inválidos.\r\n\r\nLa capacidad del grupo es igual a cero.."); }
            return resul;
        }
    }
}
