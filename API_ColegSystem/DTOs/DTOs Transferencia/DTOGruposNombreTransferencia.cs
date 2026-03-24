using API_ColegSystem.DTOs.DTOs_Simples;

namespace API_ColegSystem.DTOs.DTOs_Transferencia
{
    public class DTOGruposNombreTransferencia
    {
        public string Grado { get; set; }

        public List<DTOGrupoSimple> Grupos { get; set; } = new List<DTOGrupoSimple>();
    }
}
