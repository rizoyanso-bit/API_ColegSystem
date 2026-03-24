using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class UsuarioDocenteMaterium
{
    public int IdTblUsuarioDocente { get; set; }

    public int IdTblMateria { get; set; }

    public DateTime? FechaAsignacion { get; set; }

    public virtual TblMaterium IdTblMateriaNavigation { get; set; } = null!;

    public virtual TblUsuarioDocente IdTblUsuarioDocenteNavigation { get; set; } = null!;
}
