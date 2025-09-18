using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace FurShield.Services
{
    public class NotifyUser
    {
        private const string FromEmail = "muzammiltanoli817@gmail.com"; // your Gmail
        private const string AppPassword = "bugd qlst ahtk rfyo";       // your Gmail App Password

        // Send adoption response to the user   
        public static async Task<bool> SendAdoptionResponse(string userEmail, string userName, string petName, string status, string shelterResponse)
        {
            try
            {
                using (var smtpClient = new SmtpClient("smtp.gmail.com"))
                {
                    smtpClient.Port = 587;
                    smtpClient.Credentials = new NetworkCredential(FromEmail, AppPassword);
                    smtpClient.EnableSsl = true;

                    string subject = status == "Approved"
                        ? $"Your Adoption Request for {petName} has been Approved 🎉"
                        : $"Update on Your Adoption Request for {petName}";

                    string body = $@"
                        <h3>Hello {userName},</h3>
                        <p>Your adoption request for <b>{petName}</b> has been <b>{status}</b>.</p>
                        <p><b>Shelter's Response:</b> {shelterResponse}</p>
                        <p>Thank you for choosing to adopt and give {petName} a loving home 💕.</p>";

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(FromEmail, "Pet Shelter"),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(userEmail);

                    await smtpClient.SendMailAsync(mailMessage);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending adoption response email: {ex.Message}");
                return false;
            }
        }
    }
}
