using FurShield.Data;
using FurShield.Models;
using FurShield.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace YourApp.Controllers
{
    [Area("Site")]
    public class PetController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        public PetController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context; _environment = environment;
        }
        public IActionResult Index()
        {


            return View();
        }
        [HttpGet]
        public IActionResult Account()
        {
            var userId = User.Claims.First().Value;
            List<Pet> accounts = _context.Pets.Where(a => a.UserId == userId)

        .ToList();

            return View(accounts);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Pet account, IFormFile ImageUrl)
        {
            if (ImageUrl != null && ImageUrl.Length > 0)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "images/pets");


                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }


                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageUrl.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);


                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageUrl.CopyToAsync(fileStream);
                }


                account.ImageUrl = "/images/pets/" + uniqueFileName;
            }

            var userId = User.Claims.First().Value;
            var existingAccount = _context.Pets
           .FirstOrDefault(a => a.Name == account.Name && a.UserId == userId);

            if (existingAccount != null)
            {
                TempData["error"] = "An Pet with this name already exists.";
                ModelState.AddModelError("", "You already have an pet with this Name.");

                return View("Index", account);
            }



            account.UserId = User.Claims.First().Value;

            _context.Pets.Add(account);
            await _context.SaveChangesAsync();
            return RedirectToAction("Account");


        }



        [HttpGet]
        public async Task<IActionResult> Accountdetails(int id)
        {
            var account = await _context.Pets.Include(a => a.PetImages)

                .FirstOrDefaultAsync(a => a.PetId == id);

            if (account == null) return NotFound();




            return View(account);
        }



        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet == null)
            {
                return NotFound();
            }
            return View(pet);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Pet pet, IFormFile ImageUrl)
        {
            var existingPet = await _context.Pets.AsNoTracking()
                .FirstOrDefaultAsync(p => p.PetId == pet.PetId);

            if (existingPet == null)
            {
                return NotFound();
            }


            if (ImageUrl != null && ImageUrl.Length > 0)
            {

                if (!string.IsNullOrEmpty(existingPet.ImageUrl))
                {
                    string oldImagePath = Path.Combine(_environment.WebRootPath, existingPet.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                string uploadsFolder = Path.Combine(_environment.WebRootPath, "images/pets");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageUrl.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageUrl.CopyToAsync(fileStream);
                }

                pet.ImageUrl = "/images/pets/" + uniqueFileName;
            }
            else
            {

                pet.ImageUrl = existingPet.ImageUrl;
            }

            // Preserve UserId
            pet.UserId = existingPet.UserId;

            _context.Update(pet);
            await _context.SaveChangesAsync();

            return RedirectToAction("Account");
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet == null)
            {
                return NotFound();
            }


            if (!string.IsNullOrEmpty(pet.ImageUrl))
            {
                string imagePath = Path.Combine(_environment.WebRootPath, pet.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();

            return RedirectToAction("Account");
        }





        [HttpPost]
        public async Task<IActionResult> UploadImages(int petId, List<IFormFile> files)
        {
            var pet = await _context.Pets.FindAsync(petId);
            if (pet == null) return NotFound();

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    var filePath = Path.Combine("wwwroot/images/pets", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var petImage = new PetImage
                    {
                        PetId = petId,
                        ImageUrl = "/images/pets/" + fileName
                    };

                    _context.PetImages.Add(petImage);
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Accountdetails", new { id = petId });
        }
        [HttpPost]
        public async Task<IActionResult> DeleteImage(int id)
        {
            var petImage = await _context.PetImages.FindAsync(id);
            if (petImage == null) return NotFound();

            // Delete file from wwwroot (optional)
            var filePath = Path.Combine("wwwroot", petImage.ImageUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            _context.PetImages.Remove(petImage);
            await _context.SaveChangesAsync();

            return RedirectToAction("Accountdetails", new { id = petImage.PetId });
        }





    }
}
