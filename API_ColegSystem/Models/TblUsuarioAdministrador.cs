using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class TblUsuarioAdministrador
{
    public int IdTblUsuarioAdministrador { get; set; }

    public string Nombre { get; set; } = null!;

    public string Contraseña { get; set; } = null!;

    public string? Correo { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public bool? Activo { get; set; }
}
