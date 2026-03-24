using API_ColegSystem.DTOs;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using API_ColegSystem.Validaciones;
using API_ColegSystem.Vistas;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VistaController : ControllerBase
    {
        private readonly IVista _service;

        public VistaController(IVista service)
        {
            _service = service;
        }

        [HttpGet ("Grado")]
        public async  Task<ActionResult< List<GRADOS_COMPLETO>>> MostrarGrados()
        {
            var resul = await _service.MostrarGrados();
            return resul;
        }

        [HttpGet("GradoGrupo")]
        public async Task<ActionResult<List<VGrados_Grupo_Todos>>> GradoGrupos()
        {
            var resul = await _service.MostrarLista_GradoGrupo();
            return resul;
        }

        [HttpGet("Administradores")]
        public async Task<ActionResult<List<VAdministradorTodos>>> AdministradoresTodos()
        {
            var resul = await _service.MostrarTodosAdministradores();
            return resul;
        }

        [HttpGet("MateriaDocente")]
        public async Task<ActionResult<List<VDocenteMateria>>> DocentesMateria()
        {
            var resul = await _service.MostrarMateriasDocente();
            return resul;
        }

        [HttpGet("Docente")]
        public async Task<ActionResult<List<VDocenteInfoCompleta>>> DocnteInfoCompleto()
        {
            var resul = await _service.VDocenteInfoCompletas();
            return resul;
        }

        [HttpGet("TodasMateriasSimple")]
        public async Task<ActionResult<List<DTOMateriaAE>>> TodasLasMateriasSimple()
        {
            var resul = await _service.MostrarTodasLasMaterias();
            if(resul == null) { BadRequest(new { info = "No se encontro materia alguna" }); }
            return resul;
        }
    }
}
