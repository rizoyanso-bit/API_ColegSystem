using System.ComponentModel.DataAnnotations;

namespace API_ColegSystem.DTOs
{
    public class DTOAdministradorCompleto
    {
        public string? Nombre { get; set; }

        public string? Contraseña { get; set; }

        public string? Correo { get; set; }

        public bool? Activo { get; set; }
    }
}
