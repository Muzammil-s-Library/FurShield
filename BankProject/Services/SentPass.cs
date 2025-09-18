using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace FurShield.Services
{
    public class SendPass : IEmailSender
    {
        private const string FromEmail = "muzammiltanoli817@gmail.com"; // your Gmail
        private const string AppPassword = "bugd qlst ahtk rfyo";       // your Gmail App Password

        public static async Task<bool> SendTemplateEmail(string recipientEmail, string recipientName, string resetLink)
        {
            try
            {
                using (var smtpClient = new SmtpClient("smtp.gmail.com"))
                {
                    smtpClient.Port = 587;
                    smtpClient.Credentials = new NetworkCredential(FromEmail, AppPassword);
                    smtpClient.EnableSsl = true;

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(FromEmail, "FurShield"),
                        Subject = "Password Reset Request",
                        Body = $"<h3>Hello {recipientName},</h3><p>Click the link below to reset your password:</p><p><a href='{resetLink}'>Reset Password</a></p>",
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(recipientEmail);

                    await smtpClient.SendMailAsync(mailMessage);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending password reset email: {ex.Message}");
                return false;
            }
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            return SendEmailAsyncInternal(email, subject, htmlMessage);
        }

        private async Task SendEmailAsyncInternal(string toEmail, string subject, string htmlMessage)
        {
            using (var smtpClient = new SmtpClient("smtp.gmail.com"))
            {
                smtpClient.Port = 587;
                smtpClient.Credentials = new NetworkCredential(FromEmail, AppPassword);
                smtpClient.EnableSsl = true;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(FromEmail, "FurShield"),
                    Subject = subject,
                    Body = htmlMessage,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                await smtpClient.SendMailAsync(mailMessage);
            }
        }
    }
}
