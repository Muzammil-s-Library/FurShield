using FurShield.Data;
using FurShield.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace FurShield.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ResendEmailConfirmationModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<RegisterModel> _logger;

        public ResendEmailConfirmationModel(UserManager<ApplicationUser> userManager, IEmailSender emailSender, ILogger<RegisterModel> logger)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public void OnGet()
        {
        }
        private string GenerateOtpCode()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }
        public async Task<IActionResult> OnPostAsync(string email)
        {
         

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Verification email sent. Please check your email.");
                return Page();
            }

            if (user!=null)
            {
                var otpCode = GenerateOtpCode();
                HttpContext.Session.Remove("OtpCode");
                HttpContext.Session.SetString("OtpCode", otpCode);


                bool emailSent = await ResendEmail.SendTemplateEmail(user.Email, user.UserName, otpCode);

                if (emailSent)
                {
                    _logger.LogInformation("OTP sent. Please check your email.");
                    return RedirectToPage("/Account/RegisterConfirmation", new { email = user.Email,resent=true });
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Failed to send OTP. Please try again.");
                    return Page();
                }
                
            }
            return Page();


        }
    }
}
