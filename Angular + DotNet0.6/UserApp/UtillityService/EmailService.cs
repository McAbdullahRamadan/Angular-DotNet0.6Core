using System.Net;
using System.Net.Mail;
using UserApp.Models;

namespace UserApp.UtillityService
{
    public class EmailService : IEmailServices
    {
        private readonly IConfiguration _config;
        public EmailService(IConfiguration configuration)
        {
            _config = configuration;
        }
        public void SendEmail(EmailModel emailModel)
        {
            try
            {
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_config["EmailSettings:From"]),
                    Subject = emailModel.Subject,
                    Body = emailModel.Content,
                    IsBodyHtml = true,
                };
                mailMessage.To.Add(emailModel.To);
                using var smtpClient = new SmtpClient(_config["EmailSettings:SmtpServer"]);
                smtpClient.Port = int.Parse(_config["EmailSettings:port"]);
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential(_config["EmailSettings:Username"], _config["EmailSettings:Password"]);
                smtpClient.EnableSsl = true;

                smtpClient.Send(mailMessage);

            }
            catch (Exception e)
            {

                throw;
            }


        }
    }
}
