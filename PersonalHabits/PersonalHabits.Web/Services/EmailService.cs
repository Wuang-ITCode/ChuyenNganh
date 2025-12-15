using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace PersonalHabits.Web.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var fromEmail = _config["EmailSettings:FromEmail"];
            var password = _config["EmailSettings:Password"];
            var host = _config["EmailSettings:Host"];
            var port = int.Parse(_config["EmailSettings:Port"]);

            var message = new MailMessage
            {
                From = new MailAddress(fromEmail!, _config["EmailSettings:DisplayName"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            message.To.Add(toEmail);

            using (var smtp = new SmtpClient(host, port))
            {
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(fromEmail, password);
                await smtp.SendMailAsync(message);
            }
        }

        public async Task SendVerificationCodeAsync(string toEmail, string code)
        {
            string subject = "Mã xác nhận đăng ký tài khoản của bạn";
            string body = $@"
                <div style='font-family:Arial,sans-serif; line-height:1.6'>
                    <h2 style='color:#1E88E5'>Xin chào!</h2>
                    <p>Cảm ơn bạn đã đăng ký tài khoản trên <strong>Personal Habits</strong>.</p>
                    <p>Mã xác nhận của bạn là:</p>
                    <h1 style='letter-spacing:5px; color:#0D47A1;'>{code}</h1>
                    <p>Mã này có hiệu lực trong <b>5 phút</b>. Vui lòng không chia sẻ mã này với ai khác.</p>
                    <p>Trân trọng,<br>Đội ngũ Personal Habits 🌿</p>
                </div>";

            await SendEmailAsync(toEmail, subject, body);
        }
    }
}