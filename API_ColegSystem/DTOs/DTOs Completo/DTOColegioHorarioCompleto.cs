namespace API_ColegSystem.DTOs.DTOs_Completo
{
    public class DTOColegioHorarioCompleto
    {
        public string Turno { get; set; }
        public TimeOnly? Hora_inicio { get; set; }
        public TimeOnly? Hora_final { get; set; }
    }
}
