using API_ColegSystem.DTOs.DTOs_Completo;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IDias
    {
        Task<List<DTODiasCompleto>> ObtenerDias();
        Task<bool> ModficarDias(List<DTODiasCompleto> Dias);
    }
}
