namespace API_ColegSystem.DTOs.DTOs_Simples
{
    public class DTOHorarioGeneralSimple
    {
        public int? IdTblNivelAcademico { get; set; }

        public string? NombreHorario { get; set; }

        public string? PeriodoEscolar { get; set; }

        public DateOnly? FechaInicio { get; set; }

        public DateOnly? FechaFin { get; set; }

        public DateTime? FechaCreacion { get; set; }

        public bool? Activo { get; set; }
    }
}
