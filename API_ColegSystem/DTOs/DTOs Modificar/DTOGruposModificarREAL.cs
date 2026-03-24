using API_ColegSystem.DTOs.DTOs_Simples;

namespace API_ColegSystem.DTOs.DTOs_Modificar
{
    public class DTOGruposModificarREAL
    {
        public string GradoNombre { get; set; } // "7mo", "8vo" - EN LUGAR DE IdGrado
        public List<DTOGrupoSimple> Grupos { get; set; }
    }
}
