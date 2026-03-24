using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class ColegioNivelAcademico
{
    public int IdColegioNivelAcademico { get; set; }

    public int IdTblColegio { get; set; }

    public int IdTblNivelAcademico { get; set; }

    public DateTime? FechaAsignacion { get; set; }

    public virtual TblColegio IdTblColegioNavigation { get; set; } = null!;

    public virtual TblNivelAcademico IdTblNivelAcademicoNavigation { get; set; } = null!;
}
