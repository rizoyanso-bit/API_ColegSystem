using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Simples;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API_ColegSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdministradorController : ControllerBase
    {
        private IAdministrador _serviceAdministrador;
        public AdministradorController(IAdministrador Iadministrador)
        {
            this._serviceAdministrador = Iadministrador;
        }

        [HttpGet] //Obtiene todos los administradores su nombre y correo
        public async Task<ActionResult<List<DTOAdministradorSimple>>> ObtenerAdministradores()
        {
            var Administradores = await _serviceAdministrador.ObtenerAdministradores();
            if (Administradores == null) { return NotFound(new { info = "No se encontro ningun administrador" }); }

            return Ok(Administradores);
        }


        [HttpGet("/api/Administrador/todos")] //Devuelve todos los registros de cuentas de administrador
        public async Task<ActionResult<List<TblUsuarioAdministrador>>> GetAllAdministrador()
        {
            var resultado = await _serviceAdministrador.GetAdministrador(null, "todos");
            if (resultado == null) { return NotFound("No se encontro el usuario"); }

            return Ok(resultado);
        }

        [HttpGet("/api/Administrador/{nombre}")] //Devuelve al administrador por su nombre
        public async Task<ActionResult<TblUsuarioAdministrador>> GetAllAdministrador(string nombre)
        {
            var resultado = await _serviceAdministrador.GetAdministrador(nombre);
            if (resultado == null) { return NotFound("No se encontro el usuario"); }

            return Ok(resultado);
        }

        

        [HttpPost] //Crear un nuevo usuario administrador
        public async Task<ActionResult<DTOAdministrador>> PostAdministrador(DTOAdministrador DtoAdministrador)
        {
            //Si el usuario ya existe, devolver un error 400 (Bad Request)
            //Si no existe, devolver el usuario creado con un 201 (Created)
            var result = await _serviceAdministrador.RegistrarAdministrador(DtoAdministrador);

            if (result == null)
            {
                return BadRequest("El usuario ya existe o el nombre se escribio mal");
            }

            return CreatedAtAction(nameof(PostAdministrador), new { id = result.IdTblUsuarioAdministrador }, result);
        }

        [HttpPut("/api/Administrador/{Nombre}")] //Actualizar un usuario administrador

        public async Task<ActionResult<DTOAdministrador>> PutAdministrador(DTOAdministradorCompleto DtoAdministrador, string Nombre)
        {
            //Si el usuario no existe, devolver un error 404 (Not Found)
            //Si existe, devolver el usuario actualizado con un 200 (OK)

            //Obtiene el metodo http en string
            string HttpMetodo = Request.Method;
            var result = await _serviceAdministrador.ActualizarAdministrador(DtoAdministrador, HttpMetodo, Nombre);

            if (result == null)
            {
                return NotFound("Parece que no pudimos encontrar al usuario. Revise si el nombre, el correo electrónico o los datos enviados están completos y escritos correctamente.");
            }

            return CreatedAtAction(nameof(PutAdministrador), new { id = result.IdTblUsuarioAdministrador }, result);
        }

        [HttpPatch("/api/Administrador/{Nombre}")]

        public async Task<ActionResult<DTOAdministrador>> PatchAdministrador(DTOAdministradorCompleto dTOAdministrador, string Nombre)
        {
            //Si el usuario no existe, devolver un error 404 (Not Found)
            //Si existe, devolver el usuario actualizado con un 200 (OK)
            string httpMetodo = Request.Method;
            var result = await _serviceAdministrador.ActualizarAdministrador(dTOAdministrador, httpMetodo, Nombre);
            if (result == null)
            {
                return NotFound("Parece que no pudimos encontrar al usuario. Revise si el nombre, el correo electrónico o los datos enviados están completos y escritos correctamente.");
            }

            return CreatedAtAction(nameof(PatchAdministrador), new { id = result.IdTblUsuarioAdministrador }, result);
        }


        [HttpDelete("/api/Administrador/{nombre}")]

        public async Task<IActionResult> DeleteAdministradorPorNombre(string nombre)
        {

            var result = await _serviceAdministrador.EliminarAdministradorPorNombre(nombre);
            if (result == null)
            {
                return NotFound("No se encontro el usuario");
            }

            return Ok($"El usuario {result} ha sido eliminado exitosamente.");
        }

    }
}
