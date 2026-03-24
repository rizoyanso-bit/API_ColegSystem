using API_ColegSystem.DTOs.DTOs_Simples;

namespace API_ColegSystem.DTOs
{
    public class DTOGruposModificar
    {
        public int IdGrado { get; set; }
        public List<DTOGrupoSimple> Grupos { get; set; } = new List<DTOGrupoSimple>();
    }
}
