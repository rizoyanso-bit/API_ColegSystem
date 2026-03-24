namespace API_ColegSystem.Models
{
    public class Modulo
    {
        public int Id_Modulo { get; set; }
        public int Cantidad { get; set; }
        public int Hora_Modulo { get; set; }

        public virtual HorarioConcreto HorarioConcreto { get; set; } = null!;

    }
}
