using API_ColegSystem.DTOs.DTOs_Completo;

namespace API_ColegSystem.Services.Interfaces
{
    public interface ICorreoTutor
    {
        Task<bool> ModificaCorreoTutor(DTOCorreoTutorCompleto Tutor, string NombreEstudiante);
    }
}
