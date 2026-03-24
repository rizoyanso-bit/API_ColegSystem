namespace API_ColegSystem.DTOs
{
    public class DTOAdministradorActualizar
    {
        public string? Nombre { get; set; }

        public string? Contraseña { get; set; } = null!;

        public string? Correo { get; set; }

        public bool? Activo { get; set; }
    }
}
