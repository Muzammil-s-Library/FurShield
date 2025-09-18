using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FurShield.Data;
using FurShield.Models;
using Microsoft.AspNetCore.Identity;

namespace FurShield.Areas.Site.Controllers
{
    [Area("Site")]
    public class PetAppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PetAppointmentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Appointments/Index/{id?}
        [HttpGet]
public async Task<IActionResult> Index(int? id) // id = PetId (optional)
{
    var user = await _userManager.GetUserAsync(User);
    if (user == null)
        return RedirectToAction("Login", "Account");

    IQueryable<Appointment> query = _context.Appointments
        .Include(a => a.Veterinarian)
        .Include(a => a.Pet)
        .Where(a => a.UserId == user.Id); // always filter by logged-in user

    if (id.HasValue)
    {
        // Filter by PetId if provided
        query = query.Where(a => a.PetId == id.Value);
        ViewBag.PetId = id.Value;
    }
    else
    {
        // All pets' appointments for this user
        ViewBag.PetId = null;
    }

    var appointments = await query
        .OrderByDescending(a => a.AppointmentDate)
        .ThenByDescending(a => a.AppointmentTime)
        .ToListAsync();

    return View(appointments);
}

        [HttpGet]

        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                int petId = appointment.PetId; // store petId before deletion
                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Appointment deleted successfully!";

                // Redirect back to the pet's appointments
                return RedirectToAction("Index", new { id = petId });
            }

            TempData["Error"] = "Appointment not found!";
            return RedirectToAction("Index", new { id = appointment?.PetId });
        }




    }
}
