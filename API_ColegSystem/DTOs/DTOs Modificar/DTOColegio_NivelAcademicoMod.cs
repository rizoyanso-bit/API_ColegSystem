using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace API_ColegSystem.DTOs.DTOs_Modificar
{
    public class DTOColegio_NivelAcademicoMod
    {
        [Required]
        [NotNull]
        public List<string>? NivelesAcademicos { get; set; }
    }
}
