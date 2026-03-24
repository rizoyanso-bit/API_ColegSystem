

namespace API_ColegSystem.DTOs
{
    public class DTOColegioTransferencia
    {
        
        public string? Nombre { get; set; }

        public bool? Activo { get; set; }
        
        public virtual List<string>? NivelesAcademicos { get; set; } = new List<string>();
    }
}
