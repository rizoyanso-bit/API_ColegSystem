namespace API_ColegSystem.Models
{
    public class Colegio_horario
    {

        public int Id_colegio_horario { get; set; }
        public string Turno { get; set; }
        public TimeOnly Hora_inicio { get; set; }
        public TimeOnly Hora_final { get; set; }

        public virtual Hora_receso Hora_Receso_navegacion { get; set; } = null!;
    }
}
