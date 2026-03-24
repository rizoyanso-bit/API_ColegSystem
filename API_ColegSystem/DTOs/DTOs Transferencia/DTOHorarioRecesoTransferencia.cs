using System.ComponentModel.DataAnnotations;

namespace API_ColegSystem.DTOs.DTOs_Transferencia
{
    public class DTOHorarioRecesoTransferencia
    {
        [Required]
        public string Turno { get; set; }
        public TimeOnly? Hora_inicio { get; set; }
        public TimeOnly? Hora_final { get; set; }
    }
}
