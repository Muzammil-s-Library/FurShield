using FurShield.Data;
using FurShield.Models;
using FurShield.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FurShield.Controllers
{
    [Area("Site")]
    public class HealthRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HealthRecordsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Accounts()
        {
            var userId = User.Claims.First().Value;
            List<Pet> accounts = _context.Pets.Where(a => a.UserId == userId)

        .ToList();

            return View(accounts);
        }
        public async Task<IActionResult> Index(int id)
        {
            var pet = await _context.Pets
     .Include(p => p.Vaccinations)
     .Include(p => p.Allergies)
     .Include(p => p.Illnesses)
     .FirstOrDefaultAsync(p => p.PetId == id);

            var timeline = new List<TimelineEvent>();
            var treatmentHistories = await _context.TreatmentHistories
                .Include(th => th.Pet)                 // include related Pet
                .Include(th => th.Veterinarian)        // include related Vet
                .Where(th => th.PetId == id)
                .ToListAsync();


            timeline.AddRange(pet.Vaccinations.Select(v => new TimelineEvent
            {
                Date = v.DateGiven,
                Title = $"Vaccination: {v.VaccineName}",
                Description = $"Vet: {v.VetName}, Next Due: {v.NextDueDate?.ToShortDateString()}",
                Type = "Vaccination"
            }));


            timeline.AddRange(pet.Illnesses.Select(i => new TimelineEvent
            {
                Date = i.DiagnosedOn,
                Title = $"Illness: {i.IllnessName}",
                Description = $"Status: {i.Status}, Notes: {i.Notes}",
                Type = "Illness"
            }));


            timeline.AddRange(treatmentHistories.Select(t => new TimelineEvent
            {
                Date = t.TreatmentDate,
                Title = $"Treatment: {t.TreatmentName}",
                Description = $"Vet: {t.VetName}, Notes: {t.Notes}",
                Type = "Treatment"
            }));

            timeline = timeline.OrderBy(t => t.Date).ToList();

            var vm = new PetTimelineViewModel
            {
                Pet = pet,
                Timeline = timeline,
                TreatmentHistories = treatmentHistories
            };

            return View(vm);
        }


        [HttpGet]
        public IActionResult CreateVaccination(int petId) => View(new Vaccination { PetId = petId });

        [HttpPost]
        public async Task<IActionResult> CreateVaccination(Vaccination vaccination)
        {

            _context.Add(vaccination);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = vaccination.PetId });

        }

        [HttpGet]
        public async Task<IActionResult> EditVaccination(int id)
        {
            var record = await _context.Vaccinations.FindAsync(id);
            if (record == null) return NotFound();
            return View(record);
        }

        [HttpPost]
        public async Task<IActionResult> EditVaccination(Vaccination vaccination)
        {

            _context.Update(vaccination);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = vaccination.PetId });

        }

        [HttpGet]
        public async Task<IActionResult> DeleteVaccination(int id)
        {
            var record = await _context.Vaccinations.FindAsync(id);
            if (record != null)
            {
                _context.Vaccinations.Remove(record);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", new { id = record?.PetId });
        }

        // ----------------- Allergy -----------------
        [HttpGet]
        public IActionResult CreateAllergy(int petId) => View(new Allergy { PetId = petId });

        [HttpPost]
        public async Task<IActionResult> CreateAllergy(Allergy allergy)
        {

            _context.Add(allergy);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = allergy.PetId });

        }

        [HttpGet]
        public async Task<IActionResult> EditAllergy(int id)
        {
            var record = await _context.Allergies.FindAsync(id);
            if (record == null) return NotFound();
            return View(record);
        }

        [HttpPost]
        public async Task<IActionResult> EditAllergy(Allergy allergy)
        {

            _context.Update(allergy);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = allergy.PetId });

        }

        [HttpGet]
        public async Task<IActionResult> DeleteAllergy(int id)
        {
            var record = await _context.Allergies.FindAsync(id);
            if (record != null)
            {
                _context.Allergies.Remove(record);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", new { id = record?.PetId });
        }

        // ----------------- Illness -----------------
        [HttpGet]
        public IActionResult CreateIllness(int petId) => View(new Illness { PetId = petId });

        [HttpPost]
        public async Task<IActionResult> CreateIllness(Illness illness)
        {

            _context.Add(illness);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = illness.PetId });

        }

        [HttpGet]
        public async Task<IActionResult> EditIllness(int id)
        {
            var record = await _context.Illnesses.FindAsync(id);
            if (record == null) return NotFound();
            return View(record);
        }

        [HttpPost]
        public async Task<IActionResult> EditIllness(Illness illness)
        {

            _context.Update(illness);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = illness.PetId });

        }

        [HttpGet]
        public async Task<IActionResult> DeleteIllness(int id)
        {
            var record = await _context.Illnesses.FindAsync(id);
            if (record != null)
            {
                _context.Illnesses.Remove(record);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", new { id = record?.PetId });
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var treatment = await _context.TreatmentHistories
                .Include(t => t.Pet)
                .Include(t => t.Veterinarian)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (treatment == null)
                return NotFound();

            return View(treatment);
        }


        [HttpPost]
        public async Task<IActionResult> EditTreatment(TreatmentHistory treatment)
        {
            treatment.VeterinarianId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            _context.Update(treatment);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = treatment.PetId });

        }
        [HttpGet]
        public async Task<IActionResult> Treatments(int petId)
        {
            var pet = await _context.Pets
                .Include(p => p.TreatmentHistories)
                .ThenInclude(t => t.Veterinarian)
                .FirstOrDefaultAsync(p => p.PetId == petId);

            if (pet == null) return NotFound();

            return View(pet);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteTreatment(int id)
        {
            var record = await _context.TreatmentHistories.FindAsync(id);
            if (record != null)
            {
                _context.TreatmentHistories.Remove(record);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", new { id = record?.PetId });
        }
    }
}
