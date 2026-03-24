namespace API_ColegSystem.Models
{
    public class CapacidadTotal_Grupo 
    {
        public int id_CapacidadTotal { get; set; }
        public int IdGrupo { get; set; }

        public int? Total { get; set; }

        public Grupo Grupo { get; set; } 
    }
}
