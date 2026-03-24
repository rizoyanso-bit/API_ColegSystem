namespace API_ColegSystem.Models
{
    public class CorreoTutor
    {
        public int id_correoTutor {  get; set; }
        public int IdEstudiante { get; set; }
        public string Correo {  get; set; }
        public string NombreTutor { get; set; }
        public string Parentesco {  get; set; }

        public virtual Estudiante EstudianteReferencia { get; set; }
    }
}
