using API_ColegSystem.DTOs.DTOs_Completo;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IHorarioColegio
    {
        Task<bool> ModificarHoraColegio(DTOColegioHorarioCompleto Horario);
        Task<DTOColegioHorarioCompleto> ObtenerHorario(string Turno);

        Task<List<DTOColegioHorarioCompleto>> ObtenerTodosHorario();
    }
}
