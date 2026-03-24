using API_ColegSystem.Models;

namespace API_ColegSystem.DTOs
{
    public class DTOColegioCompleto
    {
        public int IdTblColegio { get; set; }

        public string Nombre { get; set; } = null!;

        public DateTime? FechaCreacion { get; set; }

        public bool? Activo { get; set; }

        public virtual List<string>? NivelesAcademicos { get; set; } = new List<string>();

    }
}
