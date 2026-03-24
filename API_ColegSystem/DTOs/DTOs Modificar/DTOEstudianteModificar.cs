namespace API_ColegSystem.DTOs.DTOs_Modificar
{
    public class DTOEstudianteModificar
    {
        public int? IdTblNivelAcademico { get; set; }
        public int? IdGrado { get; set; }

        public int? IdGrupo { get; set; }

        public string Nombre { get; set; } = null!;

        public string? Genero { get; set; }


    }
}
