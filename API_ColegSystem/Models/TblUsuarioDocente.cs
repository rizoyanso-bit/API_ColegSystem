using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class TblUsuarioDocente
{
    public int IdTblUsuarioDocente { get; set; }

    public string Nombre { get; set; } = null!;

    public string Contraseña { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public DateTime? FechaCreacion { get; set; }


    public virtual ICollection<AsistenciaGrupo> AsistenciaGrupos { get; set; } = new List<AsistenciaGrupo>();

    public virtual ICollection<HorarioConcreto> HorarioConcretos { get; set; } = new List<HorarioConcreto>();

    public virtual ICollection<UsuarioDocenteMaterium> UsuarioDocenteMateria { get; set; } = new List<UsuarioDocenteMaterium>();

    public virtual DocenteNivel DocenteNivelNavegacion { get; set; }
}
