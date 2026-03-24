using Microsoft.Identity.Client;
using System.Net;
using System.Net.Mail;

namespace API_ColegSystem.Correo
{
    public class CorreoEmail : ICorreoEmail
    {
        private readonly IConfiguration configuration;

        public CorreoEmail(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        //Envio la notificacion por correo electronico 
        public async Task<bool> EnviarEmail(CorreoEnviar correoEnviar)
        {

            var emailEmisor = configuration.GetValue<string>("CONFIG_EMAIL:EMAIL");
            var contraseña = configuration.GetValue<string>("CONFIG_EMAIL:CONTRASEÑA");
            var host = configuration.GetValue<string>("CONFIG_EMAIL:HOST");
            var puerto = configuration.GetValue<int>("CONFIG_EMAIL:PUERTO");


            var smtpClient = new SmtpClient(host, puerto);
            smtpClient.EnableSsl = true;
            smtpClient.UseDefaultCredentials = false;


            smtpClient.Credentials = new NetworkCredential(emailEmisor, contraseña);
            var mensaje = new MailMessage(emailEmisor!, correoEnviar.correoDestino, correoEnviar.asunto, correoEnviar.cuerpo);
            try
            {
                await smtpClient.SendMailAsync(mensaje);
                return true;
            }
            catch (Exception ex)
            {
                //Enviar una notificacion a la cuenta del admin que registro el usuario, que no se logro enviar el correo al usuario:_____ con el correo:_____
                //Para eso dewbo utilizar websocket SignalR

                return false;

            }
             
        }
    }
}
