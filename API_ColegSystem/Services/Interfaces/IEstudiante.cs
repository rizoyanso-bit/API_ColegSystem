using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.DTOs.DTOs_Modificar;
using API_ColegSystem.DTOs.DTOs_Simples;
using API_ColegSystem.DTOs.DTOs_Transferencia;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IEstudiante
    {
        Task<bool> CrearEstudiante(DTOEstudianteCompleto Estudiante);
        Task<bool> EliminarEstudiante(string Nombre);
        Task<bool> ModificarEstudiante(DTOEstudianteTransferencia Estudiante, string NombreEstudiante);

        Task<DTOEstudianteCompleto> ObtenerEstudiante(string NombreEstudiante);
        
    }
}
