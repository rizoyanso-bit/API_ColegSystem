using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class TblMaterium
{
    public int IdTblMateria { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<AsistenciaGrupo> AsistenciaGrupos { get; set; } = new List<AsistenciaGrupo>();

    public virtual HorarioConcreto HorarioConcretoNavegacion { get; set; } 

    public virtual ICollection<UsuarioDocenteMaterium> UsuarioDocenteMateria { get; set; } = new List<UsuarioDocenteMaterium>();
}
