using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Simples;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ColegioController : ControllerBase
    {
        private IColegio _serviceColegio;

        public ColegioController(IColegio IColegio)
        {
            this._serviceColegio = IColegio;
        }

        [HttpPost] //Crear un nuevo colegio
        public async Task<ActionResult> AgregarColegio(DTOColegioTransferencia DtoColegio)
        {
            //Si el colegio ya existe, devolver un error 400 (Bad Request)
            //Si no existe, devolver el colegio creado con un 201 (Created)
            var result = await _serviceColegio.RegistrarColegio(DtoColegio);
            if (result == null)
            {
                return BadRequest("El colegio ya existe o los datos estan mal escritos");
            }

            return CreatedAtAction(nameof(AgregarColegio), new { id = result.IdTblColegio }, result);
        }

        [HttpGet("{nombre}")] //Obtendo colegio por nombre
        
        public async Task<ActionResult> ObtenerColegios(string nombre)
        {
            var result = await _serviceColegio.ObtenerColegio(nombre);
            if (result == null)
            {
                return NotFound("No se encontro el colegio");
            }
            return Ok(result);
        }

        [HttpPatch("{nombre}")] //Modificar colegio por nombre

        public async Task<ActionResult> ModificarColegio(string nombre, DTOColegioSimple ColegioModificar)
        {
            var result = await _serviceColegio.ModificarColegio(nombre, ColegioModificar);
            if (result == null)
            {
                return BadRequest("Solicitud vacia o no se encontro el colegio. Revise que los campos no esten mal escrito");
            }
            return Ok(result);
        }

        //Busca si existe un colegio
        [HttpGet("ExisteColegio")]
        public async Task<ActionResult<bool>> ExisteAlgunColegio()
        {
            var  Existe = await _serviceColegio.ExisteColegio();
            if (Existe == null || Existe == false)
            {
                // En lugar de BadRequest, devolver un string vacío
                return BadRequest(false);
            }
            return Ok(true);
        }

        //Nos da el nombre del colegio
        [HttpGet("NombreColegio")]

        public async Task<ActionResult<string>> ObtenerNombreColegio()
        {
            string Nombre = await _serviceColegio.NombreColegio();
            if (string.IsNullOrEmpty(Nombre)) { return Ok(new { nombre = "Colegio" }); }
            return Ok(new{ nombre = Nombre});
        }

    }
}
