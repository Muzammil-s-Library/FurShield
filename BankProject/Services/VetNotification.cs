using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace FurShield.Services
{
    public class VetNotification : IEmailSender
    {
        private const string FromEmail = "muzammiltanoli817@gmail.com"; // your Gmail
        private const string AppPassword = "bugd qlst ahtk rfyo";       // your Gmail App Password

        public static async Task<bool> SendAppointmentNotification(string vetEmail, string vetName, string ownerName, string petName, DateTime appointmentDate, TimeSpan appointmentTime, string reason)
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
                        Subject = "New Appointment Booked",
                        Body = $@"
                    <h3>Hello {vetName},</h3>
                    <p>A new appointment has been booked with you.</p>
                    <p><b>Details:</b></p>
                    <ul>
                        <li><b>Pet Owner:</b> {ownerName}</li>
                        <li><b>Pet Name:</b> {petName}</li>
                        <li><b>Date:</b> {appointmentDate:yyyy-MM-dd}</li>
                        <li><b>Time:</b> {appointmentTime}</li>
                        <li><b>Reason:</b> {reason}</li>
                    </ul>
                    <p>Please log in to your account for more details.</p>",
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(vetEmail);

                    await smtpClient.SendMailAsync(mailMessage);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending appointment notification: {ex.Message}");
                return false;
            }
        }
        public static async Task<bool> SendUserConfirmation(
          string userEmail,
          string userName,
          string vetName,
          string petName,
          DateTime appointmentDate,
          TimeSpan appointmentTime,
          string reason)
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
                        From = new MailAddress(FromEmail, "FurShield Appointments"),
                        Subject = "Appointment Request Received",
                        Body = $@"
                    <h3>Hello {userName},</h3>
                    <p>Your appointment request has been sent to the veterinarian <b>{vetName}</b>. 
                    Once the veterinarian approves your request, you will be notified by email.</p>
                    
                    <p><b>Appointment Details:</b></p>
                    <ul>
                        <li><b>Pet Name:</b> {petName}</li>
                        <li><b>Date:</b> {appointmentDate:yyyy-MM-dd}</li>
                        <li><b>Time:</b> {appointmentTime}</li>
                        <li><b>Reason:</b> {reason}</li>
                    </ul>
                    <p>Thank you for using our service!</p>",
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(userEmail);

                    await smtpClient.SendMailAsync(mailMessage);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending user confirmation email: {ex.Message}");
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
