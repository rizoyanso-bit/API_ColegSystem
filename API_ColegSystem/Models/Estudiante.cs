using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class Estudiante
{
    public int IdEstudiante { get; set; }

    public int IdTblNivelAcademico { get; set; }

    public int? IdGrado { get; set; }

    public int? IdGrupo { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Genero { get; set; }

    public virtual Carnet? Carnet { get; set; }

    public virtual Grado? IdGradoNavigation { get; set; }

    public virtual Grupo? IdGrupoNavigation { get; set; }

    public virtual CorreoTutor CorreoTutorNavegacion { get; set; }

    public virtual TblNivelAcademico IdTblNivelAcademicoNavigation { get; set; } = null!;

    public virtual ICollection<RegistroAsistencium> RegistroAsistencia { get; set; } = new List<RegistroAsistencium>();
}
