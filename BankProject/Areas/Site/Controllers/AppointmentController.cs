using FurShield.Models;
using FurShield.Data;
using FurShield.Models;
using FurShield.Services;
using FurShield.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurShield.Areas.Site.Controllers
{
    [Area("Site")]
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AppointmentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        public async Task<IActionResult> Create(string vetId)
        {
            if (string.IsNullOrEmpty(vetId))
                return BadRequest("Vet Id is required.");

            var vet = await _context.Users.FindAsync(vetId);
            if (vet == null)
                return NotFound("Vet not found.");

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account", new { area = "Identity" });

            var pets = await _context.Pets
                .Where(p => p.UserId == user.Id)
                .ToListAsync();

            var vm = new AppointmentViewModel
            {
                Vet = vet,
                Pets = pets,
                VeterinarianId = vet.Id
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AppointmentViewModel vm)
        {
            if (vm.Reason == null) {
                vm.Reason = ".";
            }
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var vet = await _context.Users.FindAsync(vm.VeterinarianId);
            var pets = await _context.Pets.Where(p => p.UserId == user.Id).ToListAsync();
            if (vm.AppointmentDate < DateTime.Today)
            {
                ModelState.AddModelError("", "Appointment date cannot be in the past.");
                vm.Vet = vet;
                vm.Pets = pets;
                return View(vm);
            }
            if (vet == null)
            {
                ModelState.AddModelError("", "Invalid veterinarian.");
                vm.Vet = vet;
                vm.Pets = pets;
                return View(vm);
            }

            var selectedTime = TimeSpan.Parse(vm.AppointmentTime);

            var bookedCount = await _context.Appointments
                .Where(a => a.VeterinarianId == vm.VeterinarianId
                            && a.AppointmentDate == vm.AppointmentDate
                            && a.AppointmentTime == selectedTime)
                .CountAsync();


            if (bookedCount >= 1)
            {
                var alternativeSlots = new List<string>();
                DateTime checkDate = vm.AppointmentDate;

                string[] slotNames = { "Morning", "Afternoon", "Evening" };
                string[] fromTimes = { vet.MorningFrom, vet.AfternoonFrom, vet.EveningFrom };
                string[] toTimes = { vet.MorningTo, vet.AfternoonTo, vet.EveningTo };

                for (int dayOffset = 0; dayOffset < 7; dayOffset++)
                {
                    for (int i = 0; i < fromTimes.Length; i++)
                    {
                        if (!string.IsNullOrEmpty(fromTimes[i]))
                        {
                            var timeSlot = TimeSpan.Parse(fromTimes[i]);
                            var count = await _context.Appointments
                                .Where(a => a.VeterinarianId == vet.Id
                                            && a.AppointmentDate == checkDate
                                            && a.AppointmentTime == timeSlot)
                                .CountAsync();


                            if (count < 1)
                            {
                                alternativeSlots.Add($"{slotNames[i]}: {fromTimes[i]} - {toTimes[i]} (on {checkDate:yyyy-MM-dd})");
                            }
                        }
                    }
                    if (alternativeSlots.Any()) break;
                    checkDate = checkDate.AddDays(1);
                }

                vm.Vet = vet;
                vm.Pets = pets;
                vm.AlternativeSlots = alternativeSlots;
                TempData["Error"] = "Appointment Failed!";
                ModelState.Clear();
                ModelState.AddModelError("", "Sorry Failed To Book,Please Select Different Time.");
                return View(vm);
            }

            var appointment = new Appointment
            {
                VeterinarianId = vm.VeterinarianId,
                PetId = vm.PetId,
                AppointmentDate = vm.AppointmentDate,
                AppointmentTime = selectedTime,
                Reason = vm.Reason,
                UserId = user.Id
            };

            // Save appointment once
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            // Get pet info
            var pet = await _context.Pets.FindAsync(vm.PetId);

            // Notify the vet
            var vetEmailSent = await VetNotification.SendAppointmentNotification(
                vet.Email,
                vet.FullName,
                user.FullName,
                pet?.Name ?? "Unknown",
                vm.AppointmentDate,
                selectedTime,
                vm.Reason
            );

            // Notify the user
            var userEmailSent = await VetNotification.SendUserConfirmation(
                user.Email,
                user.FullName,
                vet.FullName,
                pet?.Name ?? "Unknown",
                vm.AppointmentDate,
                selectedTime,
                vm.Reason
            );

            // Check both emails before redirect
            if (vetEmailSent && userEmailSent)
            {
                TempData["Success"] = "Appointment booked successfully and notifications sent!";
            }
            else if (!vetEmailSent && !userEmailSent)
            {
                TempData["Error"] = "Appointment booked, but failed to send emails.";
            }
            else if (!vetEmailSent)
            {
                TempData["Warning"] = "Appointment booked. Email to vet failed.";
            }
            else // !userEmailSent
            {
                TempData["Warning"] = "Appointment booked. Email to you failed.";
            }

            return RedirectToAction("Receipt", new { id = appointment.Id });




        }
        [HttpGet]
        public async Task<IActionResult> Receipt(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Pet)
                .Include(a => a.Veterinarian)
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
                return NotFound();

            return View(appointment);
        }




    }

}
