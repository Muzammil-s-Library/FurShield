using FurShield.Data;
using FurShield.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace FurShield.Controllers
{
    [Area("Site")]
    public class PetDocumentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public PetDocumentsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // Show all documents of a pet
        public IActionResult Index(int petId)
        {
            var docs = _context.PetDocuments.Where(d => d.PetId == petId).ToList();
            ViewBag.PetId = petId;
            return View(docs);
        }
        // GET: Create Document
        public IActionResult Create(int petId)
        {
            ViewBag.PetId = petId;
            return View();
        }

        // POST: Create Document
        [HttpPost]
        public async Task<IActionResult> Create(int petId, IFormFile file, string documentName, string documentType)
        {
            if (file != null && file.Length > 0)
            {
                var uploads = Path.Combine(_environment.WebRootPath, "petdocs");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploads, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var doc = new PetDocument
                {
                    PetId = petId,
                    DocumentName = documentName,
                    DocumentType = documentType,
                    DocumentUrl = "/petdocs/" + uniqueFileName,
                    UploadDate = DateTime.Now
                };

                _context.PetDocuments.Add(doc);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", new { petId });
        }

        public IActionResult Edit(int id)
        {
            var doc = _context.PetDocuments.FirstOrDefault(d => d.Id == id);
            if (doc == null) return NotFound();

            return View(doc);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int petid, string documentName, string documentType, IFormFile file)
        {
            var doc = _context.PetDocuments.FirstOrDefault(d => d.Id == petid);
            if (doc == null) return NotFound();

            // Update file if new file uploaded
            if (file != null && file.Length > 0)
            {
                var uploads = Path.Combine(_environment.WebRootPath, "petdocs");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                // Delete old file
                var oldFilePath = Path.Combine(_environment.WebRootPath, doc.DocumentUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldFilePath))
                {
                    System.IO.File.Delete(oldFilePath);
                }

                // Save new file
                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploads, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                doc.DocumentUrl = "/petdocs/" + uniqueFileName;
            }

            doc.DocumentName = documentName;
            doc.DocumentType = documentType;
            doc.UploadDate = DateTime.Now;

            _context.PetDocuments.Update(doc);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new { petId = doc.PetId });
        }

        // Delete a document
        public async Task<IActionResult> Delete(int id)
        {
            var doc = _context.PetDocuments.FirstOrDefault(d => d.Id == id);
            if (doc == null) return NotFound();

            // Delete file from wwwroot
            var filePath = Path.Combine(_environment.WebRootPath, doc.DocumentUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            _context.PetDocuments.Remove(doc);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new { petId = doc.PetId });
        }
    }
}
