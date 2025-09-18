using FurShield.Data;
using FurShield.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace FurShield.Areas.Site.Controllers
{
    [Area("Site")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        public IActionResult Index()
        {
            var products = _context.Products.ToList(); // Fetch all products
            return View(products); // Pass to view
        }

       public IActionResult Team()
        {
            return View();
        }
        public async Task<IActionResult> Products(string category, string search, decimal? minPrice, decimal? maxPrice, int page = 1, int pageSize = 6)
        {
            var query = _context.Products.AsQueryable();

            // Filtering
            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Category == category);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Name.Contains(search));

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            // Pagination
            int totalItems = await query.CountAsync();
            var products = await query
                .OrderBy(p => p.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.Categories = await _context.Products.Select(p => p.Category).Distinct().ToListAsync();

            return View(products);
        }

        public async Task<IActionResult> ProductDetail(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                return NotFound();

            return View(product);
        }


        public IActionResult checkout()
        {
            return View();
        }

        public IActionResult register()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        // ✅ Fixed Veterinarians method
        public async Task<IActionResult> Veterinarians(string searchQuery, string specialization, bool? availableOnly, int page = 1, int pageSize = 6)
        {
            var query = _userManager.Users
                        .Where(u => u.UserRole == "Veterinarian" && u.Avaliable == "Available") // ✅ always only available vets
                        .AsQueryable();

            // 🔍 Apply Search
            if (!string.IsNullOrEmpty(searchQuery))
            {
                query = query.Where(u => u.FullName.Contains(searchQuery) || u.Address.Contains(searchQuery));
            }

            // 🎯 Filter by Specialization
            if (!string.IsNullOrEmpty(specialization))
            {
                query = query.Where(u => u.Specialization == specialization);
            }

            // ✅ Optional filter: only available vets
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

        public async Task<IActionResult> VetDetail(string id) // id = doctor Id
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var vet = await _userManager.FindByIdAsync(id);
            if (vet == null)
            {
                return NotFound();
            }

            return View(vet); // pass the doctor model to the view
        }

        public IActionResult Adoption()
        {
            return View();
        }

        public IActionResult AdopDetail()
        {
            return View();
        }

        public IActionResult bookappointment()
        {
            return View();
        }

    
    }
}
