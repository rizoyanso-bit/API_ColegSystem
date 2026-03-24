using API_ColegSystem.DTOs.DTOs_Completo;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IMateria
    {
        Task<bool> CrearMateria(DTOMateriaCompleto NuevaMateria);
        Task<string> EliminarMateria(DTOMateriaCompleto EliminarMateria);
    }
}
