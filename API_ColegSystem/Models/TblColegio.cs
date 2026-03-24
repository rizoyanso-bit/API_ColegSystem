using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class TblColegio
{
    public int IdTblColegio { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTime? FechaCreacion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<ColegioNivelAcademico> ColegioNivelAcademicos { get; set; } = new List<ColegioNivelAcademico>();
}
