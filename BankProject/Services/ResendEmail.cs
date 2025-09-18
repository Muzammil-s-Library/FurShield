using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace FurShield.Services
{
    public class ResendEmail : IEmailSender
    {
        private const string FromEmail = "muzammiltanoli817@gmail.com"; // your Gmail
        private const string AppPassword = "bugd qlst ahtk rfyo";       // your Gmail App Password

        public static async Task<bool> SendTemplateEmail(string recipientEmail, string recipientName, string otpCode)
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
                        Subject = "Your New OTP Code",
                        Body = $"<h3>Hello {recipientName},</h3><p>Your New OTP code is: <b>{otpCode}</b></p>",
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(recipientEmail);

                    await smtpClient.SendMailAsync(mailMessage);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending OTP email: {ex.Message}");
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
