using UserApp.Models;

namespace UserApp.UtillityService
{
    public interface IEmailServices
    {
        public void SendEmail(EmailModel emailModel);
    }
}
