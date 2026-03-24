using System.ComponentModel.DataAnnotations;

namespace API_ColegSystem.DTOs
{
    public class DTOAdministrador
    {

        [Required]
        public string Nombre { get; set; } = null!;

        [Required]
        public string Contraseña { get; set; } = null!;

        [Required]
        public string? Correo { get; set; }

        public bool? Activo { get; set; }
    }
}
