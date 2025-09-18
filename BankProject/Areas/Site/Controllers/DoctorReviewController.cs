using FurShield.Data;
using FurShield.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FurShield.Controllers
{
    [Authorize(Roles = "Veterinarian")] // only doctors can see their reviews
    [Area("Site")]
    public class DoctorReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> AllReviews()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var reviews = await _context.DoctorReviews
                .Where(r => r.DoctorId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(reviews);
        }
    }
}
