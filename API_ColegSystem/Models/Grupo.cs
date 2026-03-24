using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class Grupo
{
    public int IdGrupo { get; set; }

    public int IdGrado { get; set; }

    public string Nombre { get; set; } = null!;

    public int? CapacidadMaxima { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<AsistenciaGrupo> AsistenciaGrupos { get; set; } = new List<AsistenciaGrupo>();

    public virtual ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();

    public virtual ICollection<HorarioConcreto> HorarioConcretos { get; set; } = new List<HorarioConcreto>();

    public virtual Grado IdGradoNavigation { get; set; } = null!;
    public virtual CapacidadTotal_Grupo? CapacidadTotal_Grupo { get; set; }
}
