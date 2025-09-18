using FurShield.Data;
using FurShield.Models;
using FurShield.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FurShield.Controllers
{
    [Area("Site")]
    [Authorize]
    public class VeterinarianController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public VeterinarianController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }


        // GET: Veterinarian Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var today = DateTime.Today;
            var doctor = await _context.Users
       .Include(d => d.DoctorReviews)
       .FirstOrDefaultAsync(d => d.Id == userId);

            if (doctor == null)
            {
                return NotFound();
            }

            var avgRating = doctor.DoctorReviews.Any()
                ? doctor.DoctorReviews.Average(r => r.Rating)
                : 0;

            // Today’s Appointments
            var todayAppointments = await _context.Appointments
                .Include(a => a.Pet).ThenInclude(p => p.User)
                .Where(a => a.VeterinarianId == userId && a.AppointmentDate == today)
                .OrderBy(a => a.AppointmentTime)
                .ToListAsync();

            // Counts
            var todayCount = todayAppointments.Count;

            var newAppointments = await _context.Appointments
                .CountAsync(a => a.VeterinarianId == userId && a.IsConfirmed == "Pending");

            var cancelledAppointments = await _context.Appointments
                .CountAsync(a => a.VeterinarianId == userId && a.IsConfirmed == "Cancelled");

            var totalAppointments = await _context.Appointments
                .CountAsync(a => a.VeterinarianId == userId);

            ViewBag.AvgRating = avgRating;
            ViewBag.TotalReviews = doctor.DoctorReviews.Count;
            ViewBag.TodayAppointments = todayAppointments;
            ViewBag.TodayCount = todayCount;
            ViewBag.NewCount = newAppointments;
            ViewBag.CancelCount = cancelledAppointments;
            ViewBag.TotalCount = totalAppointments;

            return View();
        }

        // GET: Veterinarian/Appointments
        public async Task<IActionResult> Appointments(string status = "")
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var appointments = _context.Appointments
                .Include(a => a.Pet)
                .ThenInclude(p => p.User)
                .Where(a => a.VeterinarianId == userId);

            // Corrected: Filter based on the 'IsConfirmed' property
            if (!string.IsNullOrEmpty(status))
            {
                appointments = appointments.Where(a => a.IsConfirmed == status);
            }

            ViewBag.CurrentStatus = status;
            return View(await appointments.OrderBy(a => a.AppointmentDate).ToListAsync());
        }

        // POST: Veterinarian/UpdateAppointmentStatus
        [HttpPost]
        public async Task<IActionResult> UpdateAppointmentStatus(int appointmentId, string newStatus)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == appointmentId && a.VeterinarianId == userId);

            if (appointment == null)
            {
                return NotFound();
            }

            // Corrected: Update the 'IsConfirmed' property with the new status
            appointment.IsConfirmed = newStatus;
            _context.Update(appointment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Appointment status updated successfully!";
            return RedirectToAction(nameof(Appointments));
        }

        // GET: Veterinarian/PetMedicalHistory/5
        public async Task<IActionResult> PetMedicalHistory(int petId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var hasAppointment = await _context.Appointments
                .AnyAsync(a => a.PetId == petId && a.VeterinarianId == userId);

            if (!hasAppointment)
            {
                return Forbid();
            }

            var pet = await _context.Pets
                .Include(p => p.User)
                .Include(p => p.HealthRecords)
                .Include(p => p.TreatmentHistories)
                .ThenInclude(t => t.Veterinarian)
                .FirstOrDefaultAsync(p => p.PetId == petId);

            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        // GET: Veterinarian/LogTreatment/5
        public async Task<IActionResult> LogTreatment(int petId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var hasAppointment = await _context.Appointments
                .AnyAsync(a => a.PetId == petId && a.VeterinarianId == userId);

            if (!hasAppointment)
            {
                return Forbid();
            }

            var pet = await _context.Pets
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PetId == petId);

            if (pet == null)
            {
                return NotFound();
            }

            var treatment = new TreatmentHistory
            {
                PetId = petId,
                VeterinarianId = userId,
                TreatmentDate = DateTime.Now
            };

            ViewBag.Pet = pet;
            return View(treatment);
        }

        // POST: Veterinarian/LogTreatment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogTreatment(TreatmentHistory treatment)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            treatment.VeterinarianId = userId;

            var hasAppointment = await _context.Appointments
                .AnyAsync(a => a.PetId == treatment.PetId && a.VeterinarianId == userId);

            if (!hasAppointment)
            {
                return Forbid();
            }

            _context.Add(treatment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Treatment logged successfully!";
            return RedirectToAction(nameof(PetMedicalHistory), new { petId = treatment.PetId });
        }

        // GET: Veterinarian/TreatmentHistory
        public async Task<IActionResult> TreatmentHistory()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var treatments = await _context.TreatmentHistories
                .Include(t => t.Pet)
                .ThenInclude(p => p.User)
                .Where(t => t.VeterinarianId == userId)
                .OrderByDescending(t => t.TreatmentDate)
                .ToListAsync();

            return View(treatments);
        }

        // GET: Veterinarian/EditTreatment/5
        public async Task<IActionResult> EditTreatment(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var treatment = await _context.TreatmentHistories
                .Include(t => t.Pet)
                .ThenInclude(p => p.User)
                .FirstOrDefaultAsync(t => t.Id == id && t.VeterinarianId == userId);

            if (treatment == null)
            {
                return NotFound();
            }

            ViewBag.Pet = treatment.Pet;
            return View(treatment);
        }

        // POST: Veterinarian/EditTreatment/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTreatment(int id, TreatmentHistory treatment, List<IFormFile> LabResultsFiles)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (id != treatment.Id || treatment.VeterinarianId != userId)
            {
                return NotFound();
            }

            try
            {
                // Attach existing entity so EF tracks it
                _context.Update(treatment);

                // Handle uploaded files
                // Handle uploaded files
                if (LabResultsFiles != null && LabResultsFiles.Any())
                {
                    foreach (var file in LabResultsFiles)
                    {
                        if (file.Length > 0)
                        {
                            var folder = Path.Combine(_env.WebRootPath, "uploads", "labresults");
                            if (!Directory.Exists(folder))
                            {
                                Directory.CreateDirectory(folder);
                            }

                            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            var filePath = Path.Combine(folder, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            // Save relative path (so we can display it later easily)
                            treatment.LabResults.Add(new TreatmentLabResult
                            {
                                ImagePath = "/uploads/labresults/" + fileName
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Treatment updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TreatmentExists(treatment.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(TreatmentHistory));
        }
        [HttpGet]
        public async Task<IActionResult> PetDetails(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Pet Id");

            var pet = await _context.Pets
                .Include(p => p.Allergies)
                .Include(p => p.Illnesses)
                .Include(p => p.Vaccinations)
                .Include(p => p.TreatmentHistories)
                .Include(p => p.HealthRecords)
                .FirstOrDefaultAsync(p => p.PetId == id);

            if (pet == null)
                return NotFound("Pet not found.");

            return View(pet);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var treatment = await _context.TreatmentHistories
     .Include(t => t.Pet)
     .Include(t => t.Veterinarian)
     .Include(t => t.LabResults)
     .FirstOrDefaultAsync(t => t.Id == id);


            if (treatment == null)
                return NotFound();

            return View(treatment);
        }



        [HttpPost]
        public async Task<IActionResult> UploadLabResult(int treatmentId, IFormFile labImage)
        {
            if (labImage != null && labImage.Length > 0)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "labresults");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(labImage.FileName);
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await labImage.CopyToAsync(stream);
                }

                var labResult = new TreatmentLabResult
                {
                    TreatmentHistoryId = treatmentId,
                    ImagePath = "/uploads/labresults/" + fileName
                };

                _context.LabResults.Add(labResult);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Details", new { id = treatmentId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteLabResult(int id, int treatmentId)
        {
            var labResult = await _context.LabResults.FindAsync(id);
            if (labResult != null)
            {
                // delete file from server
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", labResult.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _context.LabResults.Remove(labResult);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Details", new { id = treatmentId });
        }















        private bool TreatmentExists(int id)
        {
            return _context.TreatmentHistories.Any(e => e.Id == id);
        }
    }
}