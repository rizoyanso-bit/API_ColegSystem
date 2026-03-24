namespace API_ColegSystem.Services.Interfaces
{
    public interface IPlantillaExcel
    {
        public byte[] GenerarHorarioExcel(string NivelAcademico, string Turno);
        public byte[] GenerarPlantillaDocente();
        public byte[] GenerarPlantillaMateria();
    }
}
