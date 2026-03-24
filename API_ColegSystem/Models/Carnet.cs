using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class Carnet
{
    public int IdCarnet { get; set; }

    public int IdEstudiante { get; set; }

    public string? CodigoBarras { get; set; }

    public DateOnly? FechaEmision { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    public virtual Estudiante IdEstudianteNavigation { get; set; } = null!;
}
