using FurShield.Data;

namespace FurShield.ViewModels
{
    public class VeterinarianViewModel
    {
        public IEnumerable<ApplicationUser> Veterinarians { get; set; } = new List<ApplicationUser>();

        // Pagination
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        // Search & Filter
        public string SearchQuery { get; set; }
        public string Specialization { get; set; }
        public bool? AvailableOnly { get; set; }
    }
}
