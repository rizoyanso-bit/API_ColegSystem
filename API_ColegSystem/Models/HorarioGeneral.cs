using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class HorarioGeneral
{
    public int IdHorarioGeneral { get; set; }

    public int? IdTblNivelAcademico { get; set; }

    public string? NombreHorario { get; set; }

    public string? PeriodoEscolar { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<HorarioConcreto> HorarioConcretos { get; set; } = new List<HorarioConcreto>();

    public virtual TblNivelAcademico? IdTblNivelAcademicoNavigation { get; set; }
}
