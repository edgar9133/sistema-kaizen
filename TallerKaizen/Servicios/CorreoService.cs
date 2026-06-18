namespace TallerKaizen.Servicios
{
    using Dapper;
    using Microsoft.Data.SqlClient;
    using Microsoft.Extensions.Configuration;
    using System.Net;
    using System.Net.Mail;
    using TallerKaizen.Models;

    public interface ICorreoService
    {
        Task EnviarCorreo(string para, string asunto, string cuerpo);
    }


    public class OCorreoService : ICorreoService
    {
        private readonly string _usuario;
        private readonly string _password;
        private readonly string connectionString;
        public OCorreoService(IConfiguration configuration)
        {
            _usuario = configuration["Correo:Usuario"];
            _password = configuration["Correo:Password"];
            connectionString = configuration.GetConnectionString("DefaultConnection");

        }

        public async Task EnviarCorreo(string destinatario, string asunto, string cuerpo)
        {

            var configuracion = await ConsultarConfiguracion();
            if (configuracion == null) return;


            using (var client = new SmtpClient("smtp.office365.com", configuracion.Puerto))
            {
                client.Credentials = new NetworkCredential(_usuario, _password);
                client.EnableSsl = true;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;

                client.TargetName = "STARTTLS/smtp.office365.com";

                using (var mail = new MailMessage())
                {
                    mail.From = new MailAddress(_usuario);
                    mail.To.Add(destinatario);
                    mail.Subject = asunto;
                    mail.Body = cuerpo;

                    if (!string.IsNullOrEmpty(configuracion.CC))
                    {
                        mail.CC.Add(configuracion.CC);
                    }

                    await client.SendMailAsync(mail);
                }
            }
        }

        public async Task<Configuracion> ConsultarConfiguracion()
        {
            using var connection = new SqlConnection(connectionString);

            var configuracion = await connection.QueryFirstOrDefaultAsync<Configuracion>(@"
                     SELECT cc, puerto FROM Configuracion                
                      ");

            return configuracion;

        }

    }

    public class GCorreoService : ICorreoService
    {
        private readonly string _usuario;
        private readonly string _password;
        private readonly string connectionString;

        public GCorreoService(IConfiguration configuration)
        {
            _usuario = configuration["Correo:Usuario"];
            _password = configuration["Correo:Password"];
            connectionString = configuration.GetConnectionString("DefaultConnection");

        }
        public async Task EnviarCorreo(string destinatario, string asunto, string cuerpo)
        {

            var configuracion = await ConsultarConfiguracion();

            if (configuracion == null) return;

            using var smtp = new SmtpClient("smtp.gmail.com", configuracion.Puerto)
            {
                Credentials = new NetworkCredential(_usuario, _password),
                EnableSsl = true
            };
            var mail = new MailMessage(_usuario, destinatario, asunto, cuerpo) { IsBodyHtml = false };

            if (!string.IsNullOrEmpty(configuracion.CC))
            {
                mail.CC.Add(configuracion.CC);
            }
            
            await smtp.SendMailAsync(mail);
        }

        public async Task<Configuracion> ConsultarConfiguracion()
        {
            using var connection = new SqlConnection(connectionString);

            var configuracion = await connection.QueryFirstOrDefaultAsync<Configuracion>(@"
                     SELECT cc, puerto FROM Configuracion                
                      ");

            return configuracion;

        }
    }
}
