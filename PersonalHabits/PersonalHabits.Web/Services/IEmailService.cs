using System.Threading.Tasks;

namespace PersonalHabits.Web.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendVerificationCodeAsync(string toEmail, string code);
    }
}
