using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class AsistenciaGrupo
{
    public int IdAsistenciaGrupo { get; set; }

    public int IdTblUsuarioDocente { get; set; }

    public int? IdGrado { get; set; }

    public int? IdGrupo { get; set; }

    public int IdMateria { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual Grado? IdGradoNavigation { get; set; }

    public virtual Grupo? IdGrupoNavigation { get; set; }

    public virtual TblMaterium IdMateriaNavigation { get; set; } = null!;

    public virtual TblUsuarioDocente IdTblUsuarioDocenteNavigation { get; set; } = null!;

    public virtual ICollection<RegistroAsistencium> RegistroAsistencia { get; set; } = new List<RegistroAsistencium>();
}
