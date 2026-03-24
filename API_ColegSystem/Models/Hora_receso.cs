namespace API_ColegSystem.Models
{
    public class Hora_receso
    {
        public int Id_hora_receso { get; set; }
        public TimeOnly Hora_inicio { get; set; }
        public TimeOnly Hora_final { get; set; }
        public int Id_colegio_horario { get; set; }

        public virtual Colegio_horario Colegio_Horario_referencia { get; set; } = null!;
    }
}
