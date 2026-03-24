using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Simples;
using DocumentFormat.OpenXml.Spreadsheet;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IColegio
    {
        Task<DTOColegioCompleto> RegistrarColegio(DTOColegioTransferencia colegio);
        Task<DTOColegioCompleto> ObtenerColegio(string nombre);
        Task<DTOColegioCompleto> ModificarColegio(string nombre, DTOColegioSimple ColegioModificar);

        Task<bool> ExisteColegio();
        Task<string> NombreColegio();
    }
}
