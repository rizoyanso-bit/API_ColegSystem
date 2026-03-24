using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlantillaExcelController : ControllerBase
    {
        private readonly IPlantillaExcel _Service;
        public PlantillaExcelController(IPlantillaExcel _Service)
        {
            this._Service = _Service;
        }

        [HttpGet("/api/descargar-Horario/{NivelAcademico}/{Turno}")]
        public IActionResult DescargarPlantilla(string NivelAcademico, string Turno)
        {
            var archivo = _Service.GenerarHorarioExcel(NivelAcademico, Turno);
            if (archivo == null) { BadRequest("Algo fallo"); }

            string HoraActual = DateTime.Now.ToString("HH.mm.ss");
            return File(archivo,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"Horario {NivelAcademico} {Turno} ({HoraActual}).xlsx");
        }

    }
}
