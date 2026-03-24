using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.DTOs.DTOs_Crear;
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
    public class DocenteController : ControllerBase
    {
        private readonly IDocente _service;
        public DocenteController(IDocente service)
        {
            _service = service;
        }


        [HttpPost("AgregarMateria/{Docente}")]
        public async Task<IActionResult> AgregarMaterias(List<DTOMateriaAE> Materias, string Docente)
        {
            var resul = await _service.AgregarMateria(Materias, Docente);
            if (!resul) { return BadRequest(new { info = "No se pudo agregar ninguna materia. Verifique que las materias ingresadas existan en el sistema o que no estén ya asignadas al docente." }); }
            return Ok(new { info = "Se agregaron las materias" });
        }


        [HttpDelete("EliminarMateria/{Docente}")]
        public async Task<IActionResult> EliminarMaterias(List<DTOMateriaAE> Materias, string Docente)
        {
            var resul = await _service.EliminarMateria(Materias, Docente);
            if (!resul) { return BadRequest(new { info = "No se pudo eliminar ninguna materia. Verifique que las materias ingresadas existan en el sistema o que estén asignadas al docente." }); }

            return Ok(new { info = "Se eliminaron las materias" });
        }


        [HttpPost] //Registra docente
        public async Task<IActionResult> RegistrarDocente(DTODocenteCrear2 docenteCrear)
        {
            var resultado = await _service.RegistrarDocente(docenteCrear);
            if (resultado == null)
            {
                return BadRequest( new
                {
                    info =
                    "No se pudo registrar el docente por alguna de estas razones: \n\r" +
                    "- Verifique los datos proporcionados.\n\r" +
                    "- El docente ya existe en la base de datos.\n\r" +
                    "- El nivel academico enviado no existe o es incorrecto."
                });
            }
            return Ok(new { info = resultado });
        }

        [HttpPatch("PorAdmin")] //Modifica docente pero desde el rol administrador
        public async Task<ActionResult<string>> ModificarDocente_PorAdministrador(DTODocenteModificar_porAdmin DocenteMod)
        {
            var resul = await _service.ActualizarDocente_PorAdministrador(DocenteMod);
            if (resul == null)
            {
                return BadRequest(new
                {
                    info =
                    "No se pudo Modificar el docente por alguna de estas razones: \n\r" +
                    "- Verifique los datos proporcionados.\n\r" +
                    "- El docente No existe en la base de datos.\n\r" +
                    "- El nuevo nombre ya esta en uso.\n\r" +
                    "- El nivel academico no existe o esta mal escrito."
                });
            }
            return Ok(new {info = resul });
        }

        [HttpPatch("PorDocente/{nombre}")] //Modifica docente desde el rol docente
        public async Task<ActionResult<string>> ModificarDocente_PorDocente(string nombre, DTODocenteCompleto NuevaInfo)
        {
            var resul = await _service.ActualizarDocente_PorDocente(nombre, NuevaInfo);
            if (resul == null)
            {
                return BadRequest(new
                {
                    info =
                    "No se pudo Modificar el docente por alguna de estas razones: \n\r" +
                    "- Verifique los datos proporcionados.\n\r" +
                    "- El docente No existe en la base de datos"
                });
            }
            return Ok(new { info = resul });
        }

        [HttpGet("{nombre}")] //Buscamos docente por nombre
        public async Task<ActionResult<DTODocenteTransferencia>> BuscarDocente(string nombre)
        {
            var resul = await _service.BuscarDocente(nombre);
            if (resul == null) {
                return BadRequest( new
                {
                    info =
                    "No se pudo encontrar el docente por alguna de estas razones: \n\r" +
                    "- Verifique los datos proporcionados.\n\r" +
                    "- El docente No existe en la base de datos"
                });
            }
            return Ok(new { info = resul });
        }

        [HttpDelete("{nombre}")]
        public async Task<ActionResult<string>> EliminarDocente(string nombre)
        {
            var resul = await _service.EliminarDocente(nombre);
            if (resul == null)
            {
                return BadRequest( new { info =
                    
                    "No se pudo encontrar el docente por alguna de estas razones: \n\r" +
                   "- Verifique los datos proporcionados.\n\r" +
                   "- El docente No existe en la base de datos"});
            }

            return Ok(new { info = resul });
        }

    }
}
