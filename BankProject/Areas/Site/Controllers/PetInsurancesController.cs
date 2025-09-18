using FurShield.Data;
using FurShield.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace FurShield.Controllers
{
    [Area("Site")]
    public class PetInsurancesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public PetInsurancesController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // List all insurance policies for a pet
        public IActionResult Index(int petId)
        {
            var insurances = _context.PetInsurances.Where(i => i.PetId == petId).ToList();
            ViewBag.PetId = petId;
            return View(insurances);
        }

        // GET: Create
        public IActionResult Create(int petId)
        {
            ViewBag.PetId = petId;
            return View();
        }

        // POST: Create
        [HttpPost]
        public async Task<IActionResult> Create(PetInsurance insurance, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var uploads = Path.Combine(_environment.WebRootPath, "insuranceDocs");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploads, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                insurance.InsuranceDocumentUrl = "/insuranceDocs/" + uniqueFileName;
            }

            insurance.StartDate = insurance.StartDate.Date;
            insurance.ExpiryDate = insurance.ExpiryDate.Date;

            _context.PetInsurances.Add(insurance);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new { petId = insurance.PetId });
        }

        // GET: Edit
        public IActionResult Edit(int id)
        {
            var insurance = _context.PetInsurances.FirstOrDefault(i => i.Id == id);
            if (insurance == null) return NotFound();
            return View(insurance);
        }

        // POST: Edit
        [HttpPost]
        public async Task<IActionResult> Edit(PetInsurance insurance, IFormFile file)
        {
            var existing = _context.PetInsurances.FirstOrDefault(i => i.Id == insurance.Id);
            if (existing == null) return NotFound();

            if (file != null && file.Length > 0)
            {
                // Delete old file
                if (!string.IsNullOrEmpty(existing.InsuranceDocumentUrl))
                {
                    var oldFilePath = Path.Combine(_environment.WebRootPath, existing.InsuranceDocumentUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                        System.IO.File.Delete(oldFilePath);
                }

                // Save new file
                var uploads = Path.Combine(_environment.WebRootPath, "insuranceDocs");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploads, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                existing.InsuranceDocumentUrl = "/insuranceDocs/" + uniqueFileName;
            }

            existing.PolicyNumber = insurance.PolicyNumber;
            existing.Provider = insurance.Provider;
            existing.StartDate = insurance.StartDate.Date;
            existing.ExpiryDate = insurance.ExpiryDate.Date;
            existing.PremiumAmount = insurance.PremiumAmount;

            _context.PetInsurances.Update(existing);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new { petId = existing.PetId });
        }

        // Delete
        public async Task<IActionResult> Delete(int id)
        {
            var insurance = _context.PetInsurances.FirstOrDefault(i => i.Id == id);
            if (insurance == null) return NotFound();

            if (!string.IsNullOrEmpty(insurance.InsuranceDocumentUrl))
            {
                var filePath = Path.Combine(_environment.WebRootPath, insurance.InsuranceDocumentUrl.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            _context.PetInsurances.Remove(insurance);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new { petId = insurance.PetId });
        }
    }
}
