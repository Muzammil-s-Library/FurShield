using FurShield.Data;
using FurShield.Models;
using FurShield.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;
using System.Net.Mail;
using System.Security.Claims;

[Area("Site")]
public class VetAppointmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public VetAppointmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Appointments with optional status filter
    public async Task<IActionResult> Appointments(string status)
    {
        ViewBag.CurrentStatus = status;
        var appointments = _context.Appointments
            .Include(a => a.Pet)
            .ThenInclude(p => p.User)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            appointments = appointments.Where(a => a.IsConfirmed == status);
        }

        return View(await appointments.ToListAsync());
    }

    // POST: Update appointment status
    [HttpPost]
    public async Task<IActionResult> UpdateAppointmentStatus(int appointmentId, string newStatus)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Pet)
            .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return NotFound();

        switch (newStatus)
        {
            case "Approved":
                appointment.IsConfirmed = "Approved";
                await _context.SaveChangesAsync();
                await AppointmentNotifier.SendApprovedAsync(appointment);
                break;

            case "Cancelled":
                appointment.IsConfirmed = "Cancelled";
                await _context.SaveChangesAsync();
                await AppointmentNotifier.SendCancelledAsync(appointment);
                break;

            case "Completed":
                appointment.IsConfirmed = "Completed";
                await _context.SaveChangesAsync();

                var history = new TreatmentHistory
                {
                    PetId = appointment.PetId,
                    VeterinarianId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                    TreatmentName = "Regular Appointment",
                    TreatmentDate = appointment.AppointmentDate,
                    Notes = appointment.Reason
                };
                _context.TreatmentHistories.Add(history);
                await _context.SaveChangesAsync();

                await AppointmentNotifier.SendCompletedAsync(appointment);
                break;
        }

        return RedirectToAction("Appointments", "Veterinarian");

    }

    // GET: Reschedule view


    public async Task<IActionResult> Reschedule(int id)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Pet)  // Include the Pet
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment == null) return NotFound();

        return View(appointment);
    }


    // POST: Reschedule
    [HttpPost]
    public async Task<IActionResult> Reschedule(int id, DateTime newDate)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Pet)          // include pet
            .ThenInclude(p => p.User)     // include pet owner (User)
            .Include(a => a.User)         // include direct User relation if needed
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment == null) return NotFound();

        appointment.AppointmentDate = newDate;
        appointment.IsConfirmed = "Rescheduled";
        await _context.SaveChangesAsync();

        await AppointmentNotifier.SendRescheduledAsync(appointment, newDate);

        TempData["Success"] = "Appointment Updated";
        return RedirectToAction("Appointments", "Veterinarian");
    }


    // Email helper
    private async Task SendEmail(string toEmail, string subject, string body)
    {
        // Use your preferred email sending method (SMTP, SendGrid, etc.)
        using (var client = new SmtpClient("smtp.yourserver.com"))
        {
            var mail = new MailMessage("admin@yourdomain.com", toEmail, subject, body);
            await client.SendMailAsync(mail);
        }
    }
}
