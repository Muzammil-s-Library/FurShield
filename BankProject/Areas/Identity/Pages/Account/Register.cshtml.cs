using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FurShield.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using FurShield.Services;
using Microsoft.AspNetCore.Http; // Required for session

namespace FurShield.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public class InputModel
        {


            [Required(ErrorMessage = "Full Name is required")]
            [StringLength(100, ErrorMessage = "Full Name must be less than 100 characters")]
            [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Full Name can only contain letters and spaces")]
            [Display(Name = "Full Name")]
            public string FullName { get; set; }

            [Required(ErrorMessage = "Latitude is required")]
            [RegularExpression(@"^-?\d{1,3}\.\d+$", ErrorMessage = "Invalid Latitude format")]
            [Display(Name = "Latitude")]
            public string Latitude { get; set; }

            [Required(ErrorMessage = "Longitude is required")]
            [RegularExpression(@"^-?\d{1,3}\.\d+$", ErrorMessage = "Invalid Longitude format")]
            [Display(Name = "Longitude")]
            public string Longitude { get; set; }

            [StringLength(200, ErrorMessage = "Address must be less than 200 characters")]
            [Display(Name = "Address")]
            public string? Address { get; set; }

            [Required(ErrorMessage = "Role is required")]
            [Display(Name = "Role")]
            public string Role { get; set; }

     
            [StringLength(100, ErrorMessage = "Shelter Name must be less than 100 characters")]
            [Display(Name = "Shelter Name")]
            public string? ShelterName { get; set; }
[StringLength(15, ErrorMessage = "Phone number must be less than 15 digits")]
[RegularExpression(@"^\d{10,15}$", ErrorMessage = "Enter a valid phone number (10–15 digits)")]
[Display(Name = "Phone Number")]
public string? ContactPersonName { get; set; }


            [Required(ErrorMessage = "Email is required")]
            [EmailAddress(ErrorMessage = "Invalid email format")]
            [RegularExpression(@"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$", ErrorMessage = "Email must contain a valid domain")]
            [Display(Name = "Email")]
            public string Email { get; set; }


            [Required(ErrorMessage = "Username is required")]
            [StringLength(20, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 20 characters")]
            [RegularExpression(@"^[a-zA-Z0-9_.-]+$",
                ErrorMessage = "Username can only contain letters, numbers, underscores, dots, and dashes")]
            [Display(Name = "Username")]
            public string Username { get; set; }

            [Required(ErrorMessage = "Password is required")]
            [DataType(DataType.Password)]
            [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
            [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&]).+$",
                ErrorMessage = "Password must contain at least 1 uppercase, 1 lowercase, 1 digit, and 1 special character")]
            [Display(Name = "Password")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirm Password")]
            [Compare("Password", ErrorMessage = "Passwords do not match")]
            public string ConfirmPassword { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        private string GenerateOtpCode()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            if (Input.Role == "animal-shelter")
            {
                Input.Role = "Shelter";
            }
            if (Input.Role == "pet-owner")
            {
                Input.Role = "PetOwner";
            }
            if (Input.Role == "veterinarian")
            {
                Input.Role = "Veterinarian";
            }

            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var existingUser = await _userManager.FindByEmailAsync(Input.Email);

            if (existingUser != null)
            {
                if (!existingUser.EmailConfirmed)
                {
                    // Email exists but not verified → delete old user
                    await _userManager.DeleteAsync(existingUser);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "This email is already registered and verified ! Please Login.");
                    return Page();
                }
            }

            // 🔹 Check username also
            var existingUserByUsername = await _userManager.FindByNameAsync(Input.Username);
            if (existingUserByUsername != null)
            {
                if (!existingUserByUsername.EmailConfirmed)
                {
                    // Username exists but not verified → delete old user
                    await _userManager.DeleteAsync(existingUserByUsername);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "This username is already taken and verified! Please choose another.");
                    return Page();
                }
            }

            // Create new user
            var user = new ApplicationUser
            {
                UserName = Input.Username,
                Email = Input.Email,
                FullName = Input.FullName,
                Address = Input.Address,
                UserRole = Input.Role,
                Latitude = Input.Latitude,
                Longitude = Input.Longitude,
                ShelterName = Input.ShelterName,
                ContactPersonName = Input.ContactPersonName
            };

            var result = await _userManager.CreateAsync(user, Input.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, Input.Role);

                var otpCode = GenerateOtpCode();
                HttpContext.Session.SetString("OtpCode", otpCode);


                bool emailSent = await SendEmail.SendTemplateEmail(user.Email, user.UserName, otpCode);

                if (emailSent)
                {
                    _logger.LogInformation("OTP sent. Please check your email.");
                    return RedirectToPage("/Account/RegisterConfirmation", new { email = user.Email });
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Failed to send OTP. Please try again.");
                    return Page();
                }
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }
    }
}