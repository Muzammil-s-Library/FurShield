using FurShield.Data;
using FurShield.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurShield.Areas.Site.Controllers
{
    [Area("Site")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login", "Account", new { area = "" });

            var vm = new DashboardViewModel
            {
                TotalPets = await _context.Pets.CountAsync(p => p.UserId == user.Id),
                TotalAppointments = await _context.Appointments.CountAsync(a => a.Pet.UserId == user.Id),
                TotalVaccinations = await _context.Vaccinations.CountAsync(v => v.Pet.UserId == user.Id),
                TotalInsurance = await _context.PetInsurances.CountAsync(i => i.Pet.UserId == user.Id),
                TotalDocuments = await _context.PetDocuments.CountAsync(d => d.Pet.UserId == user.Id),
                TotalHealthRecords = await _context.PetHealthRecords.CountAsync(h => h.Pet.UserId == user.Id),

                // extra details
                UpcomingAppointments = await _context.Appointments
                    .Include(a => a.Pet)
                    .Where(a => a.Pet.UserId == user.Id && a.AppointmentDate >= DateTime.Today)
                    .OrderBy(a => a.AppointmentDate)
                    .Take(5).ToListAsync(),

                RecentVaccinations = await _context.Vaccinations
                    .Include(v => v.Pet)
                    .Where(v => v.Pet.UserId == user.Id)
                    .OrderByDescending(v => v.DateGiven)
                    .Take(5).ToListAsync(),

                ActiveInsurances = await _context.PetInsurances
                    .Include(i => i.Pet)
                    .Where(i => i.Pet.UserId == user.Id && i.ExpiryDate >= DateTime.Today)
                    .OrderBy(i => i.ExpiryDate)
                    .Take(5).ToListAsync(),

                RecentIllnesses = await _context.Illnesses
                    .Include(i => i.Pet)
                    .Where(i => i.Pet.UserId == user.Id)
                    .OrderByDescending(i => i.DiagnosedOn)
                    .Take(5).ToListAsync(),

                RecentTreatments = await _context.TreatmentHistories
                    .Include(t => t.Pet)
                    .Where(t => t.Pet.UserId == user.Id)
                    .OrderByDescending(t => t.TreatmentDate)
                    .Take(5).ToListAsync(),

                RecentDocuments = await _context.PetDocuments
                    .Include(d => d.Pet)
                    .Where(d => d.Pet.UserId == user.Id)
                    .OrderByDescending(d => d.UploadDate)
                    .Take(5).ToListAsync()
            };

            return View(vm);
        }
    }
}
