using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FurShield.Data;
using FurShield.Models;
using FurShield.Models;

namespace fruni.Controllers
{
    public class CareController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CareController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Care
        public async Task<IActionResult> Index(string category = "")
        {
            var articles = _context.CareArticles.Where(a => a.IsPublished);

            if (!string.IsNullOrEmpty(category))
            {
                articles = articles.Where(a => a.Category.ToLower() == category.ToLower());
            }

            ViewBag.Categories = Enum.GetValues(typeof(CareCategory)).Cast<CareCategory>().ToList();
            ViewBag.CurrentCategory = category;

            return View(await articles.OrderByDescending(a => a.CreatedDate).ToListAsync());
        }

        // GET: Care/Article/5
        public async Task<IActionResult> Article(int id)
        {
            var article = await _context.CareArticles
                .Include(a => a.Author)
                .FirstOrDefaultAsync(a => a.Id == id && a.IsPublished);

            if (article == null)
            {
                return NotFound();
            }

            // Get related articles from same category
            var relatedArticles = await _context.CareArticles
                .Where(a => a.Category == article.Category && a.Id != article.Id && a.IsPublished)
                .Take(3)
                .ToListAsync();

            ViewBag.RelatedArticles = relatedArticles;

            return View(article);
        }

        // GET: Care/FAQ
        public IActionResult FAQ()
        {
            var faqs = new List<FAQItems>
            {
                new FAQItems { Question = "How often should I feed my pet?", Answer = "Dogs should typically be fed twice a day, while cats can be fed 2-3 times daily. Consult your veterinarian for specific recommendations.", Category = "Feeding" },
                new FAQItems { Question = "When should I start vaccinating my puppy?", Answer = "Puppies should start their vaccination series at 6-8 weeks of age, with boosters every 3-4 weeks until 16 weeks old.", Category = "Health" },
                new FAQItems { Question = "How often should I groom my pet?", Answer = "This depends on the breed and coat type. Long-haired pets may need daily brushing, while short-haired pets can be groomed weekly.", Category = "Grooming" },
                new FAQItems { Question = "What are signs of illness in pets?", Answer = "Watch for changes in appetite, energy level, bathroom habits, or behavior. Contact your vet if you notice anything unusual.", Category = "Health" },
                new FAQItems { Question = "How much exercise does my dog need?", Answer = "Most dogs need 30 minutes to 2 hours of exercise daily, depending on breed, age, and health status.", Category = "Exercise" }
            };

            return View(faqs);

        }

        public class FAQItems
        {
            public string Question { get; set; } = string.Empty;
            public string Answer { get; set; } = string.Empty;
            public string Category { get; set; } = string.Empty;
        }
    }
}
