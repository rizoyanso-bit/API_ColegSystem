using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IGrupo
    {
        public Task<ActionResult<string>> AgregarNuevoGrupos(List<DTOGruposTransferencia> Grupo_agregar);
        public Task<ActionResult<string>> EliminarGrupo(int idGrado, string nombreGrupo);
        public Task<ActionResult<string>> EliminarGrupo(List<DTOGrupos> GruposEliminar);
        public Task<ActionResult<string>> ModificarGrupo(List<DTOGruposModificar> grupoModificar);

    }
}
