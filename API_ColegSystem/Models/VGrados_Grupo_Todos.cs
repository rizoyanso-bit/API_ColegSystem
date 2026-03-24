namespace API_ColegSystem.Models
{
    public class VGrados_Grupo_Todos
    {
        public string Nivel { get; set; } = null!;
        public string Grado { get; set; } = null!;
        public string Grupo { get; set; } = null!;
        public int? Capacidad { get; set; }
        public int? Total { get; set; }
    }
}
