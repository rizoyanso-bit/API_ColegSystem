using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class RegistroAsistencium
{
    public int IdRegistroAsistencia { get; set; }

    public int IdAsistenciaGrupo { get; set; }

    public DateOnly? Fecha { get; set; }

    public int IdEstudiante { get; set; }

    public bool Asistio { get; set; }

    public bool? Justifico { get; set; }

    public bool? Tarde { get; set; }

    public string? Nota { get; set; }

    public TimeOnly? HoraRegistro { get; set; }

    public virtual AsistenciaGrupo IdAsistenciaGrupoNavigation { get; set; } = null!;

    public virtual Estudiante IdEstudianteNavigation { get; set; } = null!;
}
