using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class Grado
{
    public int IdGrado { get; set; }

    public int? IdTblNivelAcademico { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTime? FechaCreacion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<AsistenciaGrupo> AsistenciaGrupos { get; set; } = new List<AsistenciaGrupo>();

    public virtual ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();

    public virtual ICollection<Grupo> Grupos { get; set; } = new List<Grupo>();

    public virtual ICollection<HorarioConcreto> HorarioConcretos { get; set; } = new List<HorarioConcreto>();

    public virtual TblNivelAcademico? IdTblNivelAcademicoNavigation { get; set; }
}
