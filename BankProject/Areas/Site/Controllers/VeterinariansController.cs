using FurShield.Data;
using FurShield.Models;
using FurShield.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;

namespace FurShield.Controllers
{
    [Area("Site")]
    public class VeterinariansController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        public VeterinariansController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index(string searchQuery, string specialization, bool? availableOnly, int page = 1, int pageSize = 6)
        {
            var query = _userManager.Users
                        .Where(u => u.UserRole == "Veterinarian" && u.Avaliable == "Available") // ✅ always only available vets
                        .AsQueryable();

            // 🔍 Apply Search
            if (!string.IsNullOrEmpty(searchQuery))
            {
                query = query.Where(u => u.FullName.Contains(searchQuery));
            }

            // 🎯 Filter by Specialization
            if (!string.IsNullOrEmpty(specialization))
            {
                query = query.Where(u => u.Specialization == specialization);
            }

            if (availableOnly == true)
            {
                query = query.Where(u => u.Avaliable == "Available");
            }


            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var vets = await query
                        .OrderBy(u => u.FullName)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync();

            var viewModel = new VeterinarianViewModel
            {
                Veterinarians = vets,
                CurrentPage = page,
                TotalPages = totalPages,
                SearchQuery = searchQuery,
                Specialization = specialization,
                AvailableOnly = availableOnly
            };

            return View(viewModel);
        }
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var vet = await _userManager.Users
                        .Include(u => u.DoctorReviews) // ✅ include reviews
                        .FirstOrDefaultAsync(u => u.Id == id && u.UserRole == "Veterinarian");

            if (vet == null)
                return NotFound();

            return View(vet);
        }
        [HttpGet]
        public async Task<IActionResult> AutoSuggestion(int page = 1, int pageSize = 6)
        {
            // ✅ Get current logged-in user
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.Latitude) || string.IsNullOrWhiteSpace(currentUser.Longitude))
            {
                TempData["Error"] = "Location not available for current user.";
                return RedirectToAction("Index");
            }

            // ✅ Parse user's lat/lng
            if (!double.TryParse(currentUser.Latitude, out double userLat) ||
                !double.TryParse(currentUser.Longitude, out double userLng))
            {
                TempData["Error"] = "Invalid location data for current user.";
                return RedirectToAction("Index");
            }

            // ✅ Get all veterinarians with location
            var vets = await _userManager.Users
                .Where(u => u.UserRole == "Veterinarian" && u.Avaliable == "Available" &&
                            !string.IsNullOrWhiteSpace(u.Latitude) && !string.IsNullOrWhiteSpace(u.Longitude))
                .ToListAsync();

            // ✅ Calculate distance using Haversine
            var nearbyVets = vets
                .Select(v => new
                {
                    Vet = v,
                    Distance = (double.TryParse(v.Latitude, out double vetLat) &&
                                double.TryParse(v.Longitude, out double vetLng))
                                ? HaversineDistance(userLat, userLng, vetLat, vetLng)
                                : double.MaxValue // if parsing fails, push them to the end
                })
                .OrderBy(x => x.Distance) // closest first
                .Select(x => x.Vet)
                .ToList();

            var totalItems = nearbyVets.Count;
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var paginatedVets = nearbyVets
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var viewModel = new VeterinarianViewModel
            {
                Veterinarians = paginatedVets,
                CurrentPage = page,
                TotalPages = totalPages
            };

            return View("Index", viewModel);
        }

        // 🌍 Haversine formula
        private double HaversineDistance(double lat1, double lon1, double lat2, double lon2)
        {
            double R = 6371; // km
            double dLat = (lat2 - lat1) * (Math.PI / 180);
            double dLon = (lon2 - lon1) * (Math.PI / 180);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1 * (Math.PI / 180)) * Math.Cos(lat2 * (Math.PI / 180)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c; // distance in KM
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(string doctorId, string reviewerName, int rating, string comment)
        {
            if (string.IsNullOrWhiteSpace(reviewerName) || string.IsNullOrWhiteSpace(comment))
            {
                TempData["Error"] = "Name and Comment are required!";
                return RedirectToAction("Details", new { id = doctorId });
            }

            var review = new DoctorReview
            {
                DoctorId = doctorId,
                ReviewerName = reviewerName,
                Rating = rating,
                Comment = comment
            };

            _context.DoctorReviews.Add(review);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = doctorId });
        }


    }
}
