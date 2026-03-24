using API_ColegSystem.DTOs.DTOs_Simples;

namespace API_ColegSystem.DTOs.DTOs_Transferencia
{
    public class DTOGruposTransferencia
    {
        public int IdGrado { get; set; }

        private DateTime? FechaCreacion { get; set; }

        public bool? Activo { get; set; }

        public List<DTOGrupoSimple> Grupos { get; set; } = new List<DTOGrupoSimple>();
    }
}
