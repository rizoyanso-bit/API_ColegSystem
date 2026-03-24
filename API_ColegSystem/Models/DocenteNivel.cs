namespace API_ColegSystem.Models
{
    public class DocenteNivel
    {
        public int Id_DocenteNivel { get; set; }
        public int IdTblUsuarioDocente { get; set; }
        public int IdTblNivelAcademico { get; set; }

        public virtual TblUsuarioDocente UsuarioDocenteReferencia { get; set; } = null!;
        public virtual TblNivelAcademico NivelAcademicoReferencia { get; set; } = null!;
    }
}
