using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using FurShield.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FurShield.Areas.Identity.Pages.Account.Manage
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public IndexModel(UserManager<ApplicationUser> userManager,
                          SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [TempData]
        public string StatusMessage { get; set; }

        public string Username { get; set; }   // display only

        public class InputModel
        {
            [Display(Name = "Username")]
            public string Username { get; set; }

            [Phone]
            [Display(Name = "Phone number")]
            public string PhoneNumber { get; set; }

            [Required]
            [Display(Name = "Full name")]
            public string FullName { get; set; }

            [Display(Name = "Address")]
            public string Address { get; set; }

            // Vet
            [Display(Name = "Specialization")]
            public string? Specialization { get; set; }

            [Display(Name = "Years of Experience")]
            public int? ExperienceYears { get; set; }

            // ✅ Morning
            [Display(Name = "Morning From")]
            public string? MorningFrom { get; set; }

            [Display(Name = "Morning To")]
            public string? MorningTo { get; set; }

            // ✅ Afternoon
            [Display(Name = "Afternoon From")]
            public string? AfternoonFrom { get; set; }

            [Display(Name = "Afternoon To")]
            public string? AfternoonTo { get; set; }

            // ✅ Evening
            [Display(Name = "Evening From")]
            public string? EveningFrom { get; set; }

            [Display(Name = "Evening To")]
            public string? EveningTo { get; set; }

            public string? ProfileImagePath { get; set; } // Display saved image

            // Shelter
            [Display(Name = "Shelter Name")]
            public string? ShelterName { get; set; }
            // Shelter
            [Display(Name = "Availability Status")]
            public string AvailabilityStatus { get; set; }

            [Display(Name = "Contact Person")]
            public string? ContactPersonName { get; set; }
        }


        [BindProperty]
        public InputModel Input { get; set; }

        private async Task LoadAsync(ApplicationUser user)
        {
            var phoneNumber = await _userManager.GetPhoneNumberAsync(user);

            Username = await _userManager.GetUserNameAsync(user);

            Input = new InputModel
            {
                Username = Username,
                PhoneNumber = phoneNumber,
                FullName = user.FullName,

                Specialization = user.Specialization,
                ExperienceYears = user.ExperienceYears,
                Address=user.Address,
                MorningFrom = user.MorningFrom,
                MorningTo = user.MorningTo,
                AfternoonFrom = user.AfternoonFrom,
                AfternoonTo = user.AfternoonTo,
                EveningFrom = user.EveningFrom,
                EveningTo = user.EveningTo,
                AvailabilityStatus = user.Avaliable,
                ShelterName = user.ShelterName,
                ContactPersonName = user.ContactPersonName,
                ProfileImagePath = user.ProfileImagePath   // ✅
            };

        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound("Unable to load user.");

            await LoadAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(IFormFile ProfileImage)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound("Unable to load user.");
   



            if (User.IsInRole("Shelter"))
            {
                if (string.IsNullOrWhiteSpace(Input.ShelterName))
                    ModelState.AddModelError(nameof(Input.ShelterName), "Shelter Name is required for shelters.");
                if (string.IsNullOrWhiteSpace(Input.ContactPersonName))
                    ModelState.AddModelError(nameof(Input.ContactPersonName), "Contact Person is required for shelters.");
            }


            // ✅ Phone update (unchanged)
            var phoneNumber = await _userManager.GetPhoneNumberAsync(user);
            if (Input.PhoneNumber != phoneNumber)
            {
                var setPhoneResult = await _userManager.SetPhoneNumberAsync(user, Input.PhoneNumber);
                if (!setPhoneResult.Succeeded)
                {
                    foreach (var err in setPhoneResult.Errors)
                        ModelState.AddModelError(string.Empty, err.Description);
                    return Page();
                }
            }

            // ✅ Handle Profile Image Upload
            if (ProfileImage != null && ProfileImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/profiles");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ProfileImage.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ProfileImage.CopyToAsync(stream);
                }

                user.ProfileImagePath = uniqueFileName;
            }

            // Common
            user.FullName = Input.FullName;

            // Vet
            if (User.IsInRole("Veterinarian"))
            {
                user.Specialization = Input.Specialization;
                user.ExperienceYears = Input.ExperienceYears;
                user.Avaliable = Input.AvailabilityStatus;
                user.MorningFrom = Input.MorningFrom;
                user.MorningTo = Input.MorningTo;
                user.AfternoonFrom = Input.AfternoonFrom;
                user.AfternoonTo = Input.AfternoonTo;
                user.EveningFrom = Input.EveningFrom;
                user.EveningTo = Input.EveningTo;
                user.Address = Input.Address;
            }

            // Shelter
            if (User.IsInRole("Shelter"))
            {
                user.ShelterName = Input.ShelterName;
                user.ContactPersonName = Input.ContactPersonName;
                user.Address = Input.Address;
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);
                return Page();
            }

            await _signInManager.RefreshSignInAsync(user);
            StatusMessage = "Your profile has been updated";
            return RedirectToPage();
        }



    }
}