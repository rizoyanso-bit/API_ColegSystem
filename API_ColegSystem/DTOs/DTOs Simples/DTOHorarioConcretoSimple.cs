namespace API_ColegSystem.DTOs.DTOs_Simples
{
    public class DTOHorarioConcretoSimple
    {
        public int IdHorarioGeneral { get; set; }

        public int? ID_MODULO { get; set; }

        public string Dia { get; set; } = null!;

        public int IdTblUsuarioDocente { get; set; }

        public TimeOnly? HoraInicio { get; set; }

        public TimeOnly? HoraFinal { get; set; }

        public int? IdGrado { get; set; }//

        public int? IdGrupo { get; set; }

        public DateTime? FechaCreacion { get; set; }

        public bool? Activo { get; set; }

        public int IdTblMateria { get; set; }

    }
}
