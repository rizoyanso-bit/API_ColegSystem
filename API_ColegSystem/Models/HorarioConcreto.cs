using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class HorarioConcreto
{
    public int IdHorarioConcreto { get; set; }

    public int IdHorarioGeneral { get; set; }

    public int? ID_MODULO { get; set; } 

    public string Dia { get; set; } = null!;

    public int IdTblUsuarioDocente { get; set; }

    public TimeOnly? HoraInicio { get; set; }

    public TimeOnly? HoraFinal { get; set; }

    public int? IdGrado { get; set; }

    public int? IdGrupo { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public bool? Activo { get; set; }

    public int IdTblMateria { get; set; }

    public virtual Grado? IdGradoNavigation { get; set; }

    public virtual Grupo? IdGrupoNavigation { get; set; }

    public virtual Modulo Id_Modulo { get; set; } = null!;

    public virtual TblMaterium TblMateriaReferencia { get; set; } = null!;

    public virtual HorarioGeneral IdHorarioGeneralNavigation { get; set; } = null!;

    public virtual TblUsuarioDocente IdTblUsuarioDocenteNavigation { get; set; } = null!;

    
}
