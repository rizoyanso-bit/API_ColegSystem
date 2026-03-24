using ClosedXML.Excel;

namespace API_ColegSystem.DTOs
{
    public class DTOCamposHorarioExcel
    {
        public string? NombreHorario { get; set; }

        public string? PeriodoEscolar { get; set; }

        public DateOnly? FechaInicio { get; set; }

        public DateOnly? FechaFin { get; set; }
    }
}
