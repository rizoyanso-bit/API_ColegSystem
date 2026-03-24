using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace API_ColegSystem.DTOs
{
    public class DTOColegio_NivelAcademicoTransferencia
    {
        [Required]
        [NotNull]
        public int idColegio {  get; set; }
        [Required]
        [NotNull]
        public List<string>? NivelesAcademicos { get; set; }
    }
}
