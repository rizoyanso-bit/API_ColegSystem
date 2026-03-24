using API_ColegSystem.DTOs.DTOs_Completo;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IModulo
    {
        Task<bool> ModificarModulo(DTOModuloCompleto modulo);
        Task<DTOModuloCompleto> ObtenerModulo();
    }
}
