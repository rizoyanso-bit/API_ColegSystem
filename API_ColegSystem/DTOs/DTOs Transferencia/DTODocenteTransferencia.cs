namespace API_ColegSystem.DTOs.DTOs_Transferencia
{
    public class DTODocenteTransferencia
    {
        public int IdTblUsuarioDocente { get; set; }

        public string Nombre { get; set; } = null!;

        public string Contraseña { get; set; } = null!;

        public string Correo { get; set; } = null!;
    }
}
