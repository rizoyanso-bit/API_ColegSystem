using API_ColegSystem.DTOs.DTOs_Transferencia;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IHoraReceso
    {
        Task<bool> ModificarReceso(DTOHorarioRecesoTransferencia Receso);
        Task<DTOHorarioRecesoTransferencia> ObtenerReceso(string Turno);
        
    }
}
