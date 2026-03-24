using System.ComponentModel.DataAnnotations;

namespace API_ColegSystem.DTOs.DTOs_Modificar
{
    public class DTODocenteModificar_porAdmin
    {
        [Required]
        public string Nombre { get; set; }
        public string? NuevoNombre { get; set; }
        public string? NivelAcademico { get; set; }

    }
}
