using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using FurShield.Models; // make sure you have Appointment, Pet, User models here

namespace FurShield.Services
{
    public class AppointmentNotifier
    {
        private const string FromEmail = "muzammiltanoli817@gmail.com"; // your Gmail
        private const string AppPassword = "bugd qlst ahtk rfyo";       // your Gmail App Password

        // Appointment Approved
        public static async Task<bool> SendApprovedAsync(Appointment appointment)
        {
            string subject = "Appointment Approved";
            string body = $@"
                <h3>Hello {appointment.Pet.User.FullName},</h3>
                <p>Your appointment for <b>{appointment.Pet.Name}</b> has been <b>approved</b>.</p>
                <p>We look forward to seeing you on <b>{appointment.AppointmentDate:MMMM dd, yyyy}</b>.</p>";

            return await SendEmailAsync(appointment.Pet.User.Email, subject, body);
        }

        // Appointment Cancelled
        public static async Task<bool> SendCancelledAsync(Appointment appointment)
        {
            string subject = "Appointment Cancelled";
            string body = $@"
                <h3>Hello {appointment.Pet.User.FullName},</h3>
                <p>Unfortunately, your appointment for <b>{appointment.Pet.Name}</b> has been <b>cancelled</b>.</p>
                <p>Please contact us if you would like to reschedule.</p>";

            return await SendEmailAsync(appointment.Pet.User.Email, subject, body);
        }

        // Appointment Completed
        public static async Task<bool> SendCompletedAsync(Appointment appointment)
        {
            string subject = "Thank You for Visiting Us";
            string body = $@"
                <h3>Hello {appointment.Pet.User.FullName},</h3>
                <p>Thank you for visiting us on <b>{appointment.AppointmentDate:MMMM dd, yyyy}</b> with your pet <b>{appointment.Pet.Name}</b>.</p>
                <p>We hope everything went smoothly. If you have any concerns, please don’t hesitate to reach out.</p>
                <p>We appreciate your trust in us and look forward to serving you again.</p>
                <br/>
                <b>Best regards,<br/>Your Pet Clinic Team</b>";

            return await SendEmailAsync(appointment.Pet.User.Email, subject, body);
        }
        // Appointment Rescheduled
        public static async Task<bool> SendRescheduledAsync(Appointment appointment, DateTime newDate)
        {
            string subject = "Appointment Rescheduled";
            string body = $@"
        <h3>Hello {appointment.Pet.User.FullName},</h3>
        <p>Your appointment for <b>{appointment.Pet.Name}</b> has been <b>rescheduled</b>.</p>
        <p>New Date & Time: <b>{newDate:MMMM dd, yyyy HH:mm}</b></p>
        <p>Please contact us if you have any questions.</p>
        <br/>
        <b>Best regards,<br/>Your Pet Clinic Team</b>";

            return await SendEmailAsync(appointment.Pet.User.Email, subject, body);
        }

        // 📩 Reusable private sender
        private static async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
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
                        From = new MailAddress(FromEmail, "Pet Clinic"),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(toEmail);

                    await smtpClient.SendMailAsync(mailMessage);
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending appointment email: {ex.Message}");
                return false;
            }
        }
    }
}
