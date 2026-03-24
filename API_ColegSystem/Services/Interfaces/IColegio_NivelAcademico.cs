using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Modificar;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IColegio_NivelAcademico
    {
        
        

        Task<string> AgregarNivelAcademico(DTOColegio_NivelAcademicoMod nivelesAgregar, string Colegio);
        Task<List<DTONivelAcademicosTransferencia>> ObtenerNivelesAcademicos();

        Task<string> EliminarNivelAcademico(DTOColegio_NivelAcademicoMod nivelesEliminar, string Colegio);

    }
}
