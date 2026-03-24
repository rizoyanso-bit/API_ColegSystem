namespace API_ColegSystem.Correo
{
    public interface ICorreoEmail
    {
       Task<bool> EnviarEmail(CorreoEnviar correoEnviar);
    }
}
