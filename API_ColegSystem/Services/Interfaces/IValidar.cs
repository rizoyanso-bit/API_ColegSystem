using API_ColegSystem.DTOs.DTOs_Transferencia;
using Microsoft.AspNetCore.Mvc;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IValidar
    {
        Task<bool> ValidarCredencialesAdministrador(DTOValidarTransferencia adminCredenciales);
        Task<bool> ValidarCredencialesDocente(DTOValidarTransferencia docenteCredenciales);

        public  Task<ActionResult<bool>> ValidarHorarioExcel(IFormFile Horario);
    }
}
