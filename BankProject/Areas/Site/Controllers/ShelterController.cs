using FurShield.Models;
using FurShield.Models;
using FurShield.Data;
using FurShield.Models;
using FurShield.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Security.Claims;

namespace FurShield.Controllers
{
    [Area("Site")]



    public class ShelterController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ShelterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Shelter Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.Users.FindAsync(userId);

            // Pets data
            var totalPets = await _context.AdoptablePets.CountAsync(p => p.ShelterId == userId);
            var availablePets = await _context.AdoptablePets.CountAsync(p => p.ShelterId == userId && !p.IsAdopted);
            var adoptedPets = await _context.AdoptablePets.CountAsync(p => p.ShelterId == userId && p.IsAdopted);
            var pendingInterests = await _context.AdoptionInterests
                .Include(ai => ai.AdoptablePet)
                .CountAsync(ai => ai.AdoptablePet.ShelterId == userId && ai.Status == "Pending");

            ViewBag.TotalPets = totalPets;
            ViewBag.AvailablePets = availablePets;
            ViewBag.AdoptedPets = adoptedPets;
            ViewBag.PendingInterests = pendingInterests;

            var recentInterests = await _context.AdoptionInterests
                .Include(ai => ai.AdoptablePet)
                .Where(ai => ai.AdoptablePet.ShelterId == userId)
                .OrderByDescending(ai => ai.SubmittedDate)
                .Take(5)
                .ToListAsync();

            ViewBag.RecentInterests = recentInterests;

            // ✅ Products created by this shelter
            var products = await _context.Products
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.Id)
                .Take(5) // show latest 5 products
                .ToListAsync();

            ViewBag.Products = products;

            // ✅ Recent product reviews (join with products of this shelter only)
            var productReviews = await _context.ProductReviews
                .Include(r => r.Product)
                .Where(r => r.Product.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Take(5)
                .ToListAsync();

            ViewBag.ProductReviews = productReviews;

            return View();
        }

        // GET: Shelter/AdoptablePets
        public async Task<IActionResult> AdoptablePets()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var pets = await _context.AdoptablePets
                .Where(p => p.ShelterId == userId)
                .OrderByDescending(p => p.ListedDate)
                .ToListAsync();

            return View(pets);
        }

        // GET: Shelter/AddPet
        public IActionResult AddPet()
        {
            return View();
        }

        // POST: Shelter/AddPet
        [HttpPost]

        public async Task<IActionResult> AddPet(AdoptablePet pet, IFormFile ImageFile)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            pet.ShelterId = userId;


            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/pets");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                // Save relative path in DB
                pet.ImageUrl = "/images/pets/" + uniqueFileName;


                _context.Add(pet);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Pet added successfully!";
                return RedirectToAction(nameof(AdoptablePets));
            }

            return View(pet);
        }
        // GET: Shelter/EditPet/5
        public async Task<IActionResult> EditPet(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var pet = await _context.AdoptablePets
                .FirstOrDefaultAsync(p => p.Id == id && p.ShelterId == userId);

            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        // POST: Shelter/EditPet/5
        [HttpPost]

        public async Task<IActionResult> EditPet(int id, AdoptablePet pet, IFormFile? ImageFile)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (id != pet.Id || pet.ShelterId != userId)
            {
                return NotFound();
            }

            try
            {
                // Load the existing pet from DB (so we don’t lose existing ImageUrl)
                var existingPet = await _context.AdoptablePets.FindAsync(id);
                if (existingPet == null)
                {
                    return NotFound();
                }

                // Update editable fields
                existingPet.Name = pet.Name;
                existingPet.Species = pet.Species;
                existingPet.Breed = pet.Breed;
                existingPet.Age = pet.Age;
                existingPet.Gender = pet.Gender;
                existingPet.HealthStatus = pet.HealthStatus;
                existingPet.Description = pet.Description;

                // Handle image replacement
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/pets");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    // Replace old image path
                    existingPet.ImageUrl = "/images/pets/" + uniqueFileName;
                }

                _context.Update(existingPet);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Pet updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AdoptablePetExists(pet.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(AdoptablePets));



        }


        // GET: Shelter/PetCareLog/5
        public async Task<IActionResult> PetCareLog(int petId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var pet = await _context.AdoptablePets
                .Include(p => p.CareLog)
                .FirstOrDefaultAsync(p => p.Id == petId && p.ShelterId == userId);

            if (pet == null)
            {
                return NotFound();
            }

            ViewBag.Pet = pet;
            return View(pet.CareLog.OrderByDescending(c => c.CareDate).ToList());
        }

        // GET: Shelter/AddCareLog/5
        public async Task<IActionResult> AddCareLog(int petId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var pet = await _context.AdoptablePets
                .FirstOrDefaultAsync(p => p.Id == petId && p.ShelterId == userId);

            if (pet == null)
            {
                return NotFound();
            }

            var careLog = new PetCareLog
            {
                AdoptablePetId = petId,
                CareDate = DateTime.Now
            };

            ViewBag.Pet = pet;
            ViewBag.CareTypes = Enum.GetValues(typeof(CareType)).Cast<CareType>().ToList();
            return View(careLog);
        }

        // POST: Shelter/AddCareLog
        [HttpPost]

        public async Task<IActionResult> AddCareLog(PetCareLog careLog)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Verify pet belongs to this shelter
            var pet = await _context.AdoptablePets
                .FirstOrDefaultAsync(p => p.Id == careLog.AdoptablePetId && p.ShelterId == userId);

            if (pet == null)
            {
                return NotFound();
            }


            _context.Add(careLog);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Care log added successfully!";
            return RedirectToAction(nameof(PetCareLog), new { petId = careLog.AdoptablePetId });


            ViewBag.Pet = pet;
            ViewBag.CareTypes = Enum.GetValues(typeof(CareType)).Cast<CareType>().ToList();
            return View(careLog);
        }

        public async Task<IActionResult> AdoptionInterests(string status = "")
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var interests = _context.AdoptionInterests
                .Include(ai => ai.AdoptablePet)
                .Where(ai => ai.AdoptablePet.ShelterId == userId);

            if (!string.IsNullOrEmpty(status))
            {
                interests = interests.Where(ai => ai.Status == status);
            }

            ViewBag.CurrentStatus = status;
            return View(await interests.OrderByDescending(ai => ai.SubmittedDate).ToListAsync());
        }


        public async Task<IActionResult> RespondToInterest(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var interest = await _context.AdoptionInterests
                .Include(ai => ai.AdoptablePet)
                .FirstOrDefaultAsync(ai => ai.Id == id && ai.AdoptablePet.ShelterId == userId);

            if (interest == null)
            {
                return NotFound();
            }

            return View(interest);
        }


        [HttpPost]
        public async Task<IActionResult> RespondToInterest(int id, string status, string response)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var interest = await _context.AdoptionInterests
                .Include(ai => ai.AdoptablePet)
                .FirstOrDefaultAsync(ai => ai.Id == id && ai.AdoptablePet.ShelterId == userId);
            var ids = userId;
            if (interest == null)
            {
                return NotFound();
            }

            interest.Status = status;
            interest.ShelterResponse = response;
            interest.ResponseDate = DateTime.Now;

            if (status == "Approved")
            {
                // Mark adoptable pet as adopted
                interest.AdoptablePet.IsAdopted = true;
                interest.AdoptablePet.AdoptedDate = DateTime.Now;
                interest.AdoptablePet.AdopterEmail = interest.AdopterEmail;

                // Create new Pet for the adopter
                var adoptedPet = new Pet
                {
                    Name = interest.AdoptablePet.Name,
                    Species = interest.AdoptablePet.Species,
                    Breed = interest.AdoptablePet.Breed,
                    Age = interest.AdoptablePet.Age,
                    MedicalHistory = interest.AdoptablePet.HealthStatus, // mapping shelter's health status to MedicalHistory
                    ImageUrl = interest.AdoptablePet.ImageUrl,
                    UserId = ids, // adopter's user id

                };

                _context.Pets.Add(adoptedPet);
            }

            _context.Update(interest);
            await _context.SaveChangesAsync();

            // Send email notification to adopter
            await NotifyUser.SendAdoptionResponse(
                interest.AdopterEmail,
                interest.AdopterName,
                interest.AdoptablePet.Name,
                status,
                response
            );

            TempData["Success"] = "Response sent successfully!";
            return RedirectToAction(nameof(AdoptionInterests));
        }

  
        [AllowAnonymous]
        public async Task<IActionResult> Browse(string species = "", string search = "", int page = 1, int pageSize = 6)
        {
            var pets = _context.AdoptablePets
                .Include(p => p.Shelter)
                .Where(p => !p.IsAdopted);

            if (!string.IsNullOrEmpty(species))
            {
                pets = pets.Where(p => p.Species.ToLower() == species.ToLower());
            }

            if (!string.IsNullOrEmpty(search))
            {
                pets = pets.Where(p => p.Name.Contains(search) || p.Breed.Contains(search) || p.Description.Contains(search));
            }

            var totalPets = await pets.CountAsync();
            var totalPages = (int)Math.Ceiling(totalPets / (double)pageSize);

            var pagedPets = await pets
                .OrderByDescending(p => p.ListedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentSpecies = species;
            ViewBag.SearchTerm = search;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(pagedPets);
        }



        [AllowAnonymous]
        public async Task<IActionResult> PetDetails(int id)
        {
            var pet = await _context.AdoptablePets
                .Include(p => p.Shelter)
                .Include(p => p.Comments) // ✅ include comments
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsAdopted);

            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int adoptablePetId, string userName, int rating, string commentText)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(commentText))
            {
                TempData["Error"] = "Name and Comment are required!";
                return RedirectToAction("PetDetails", new { id = adoptablePetId });
            }

            var comment = new PetComment
            {
                AdoptablePetId = adoptablePetId,
                UserName = userName,
                Rating = rating,
                CommentText = commentText
            };

            _context.PetComments.Add(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("PetDetails", new { id = adoptablePetId });
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ExpressInterest(AdoptionInterest interest)
        {

            _context.Add(interest);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Your interest has been submitted! The shelter will contact you soon.";
            return RedirectToAction(nameof(PetDetails), new { id = interest.AdoptablePetId });


            var pet = await _context.AdoptablePets
                .Include(p => p.Shelter)
                .FirstOrDefaultAsync(p => p.Id == interest.AdoptablePetId);

            return View("PetDetails", pet);
        }

        private bool AdoptablePetExists(int id)
        {
            return _context.AdoptablePets.Any(e => e.Id == id);
        }
    }
}
