using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class TblNivelAcademico
{
    public int IdTblNivelAcademico { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTime? FechaCreacion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<ColegioNivelAcademico> ColegioNivelAcademicos { get; set; } = new List<ColegioNivelAcademico>();

    public virtual ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();

    public virtual ICollection<Grado> Grados { get; set; } = new List<Grado>();

    public virtual ICollection<HorarioGeneral> HorarioGenerals { get; set; } = new List<HorarioGeneral>();

    public virtual DocenteNivel DocenteNivelNavegacion { get; set; }
}
