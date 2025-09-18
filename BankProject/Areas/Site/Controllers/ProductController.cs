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
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Products with filters + pagination
        public async Task<IActionResult> Index(string category, string search, decimal? minPrice, decimal? maxPrice, int page = 1, int pageSize = 6)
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
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.Categories = await _context.Products.Select(p => p.Category).Distinct().ToListAsync();

            // Pass filters back for pagination links
            ViewBag.Category = category;
            ViewBag.Search = search;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            return View(products);
        }

        // Product detail page
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Reviews) // ✅ also fetch reviews
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // ✅ Add Review (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(ProductReview review)
        {
            

            review.CreatedAt = DateTime.Now;

            _context.ProductReviews.Add(review);
            await _context.SaveChangesAsync();

            // Redirect back to product details page after adding review
            return RedirectToAction("Details", new { id = review.ProductId });
        }


        // Add to cart
      
        public IActionResult AddToCart(int id)
        {
            if (!User.Identity.IsAuthenticated)
            {
                // 👇 Redirect to Identity login page and return user back here after login
                return RedirectToAction("Login", "Account", new { area = "Identity"});
            }
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1,
                    ImageUrl = product.ImageUrl,
                    UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) // 👈 assign owner
                });
            }

            else
            {
                item.Quantity++;
            }

            SaveCart(cart);
            return RedirectToAction("Cart");
        }

        // Remove from cart
        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);

            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }

            return RedirectToAction("Cart");
        }

        // Show cart
        public IActionResult Cart()
        {
            return View(GetCart());
        }

        // Helpers
        private List<CartItem> GetCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // unique session key per user
            var key = $"Cart_{userId}";

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(key);
            return cart ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var key = $"Cart_{userId}";

            HttpContext.Session.SetObjectAsJson(key, cart);
        }
       
        [Authorize] // ✅ ensure only logged-in users can checkout
        public IActionResult Checkout()
        {
            var cart = GetCart();

            if (cart == null || !cart.Any())
            {
                // No items in cart
                return RedirectToAction("Cart");
            }

            // Clear the cart after order placed
            SaveCart(new List<CartItem>());

            // You could save order to DB here if needed

            return View("OrderSlip", cart); // 👈 pass cart to slip view
        }

    }
}
