using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GamerVault.Data;
using GamerVault.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace GamerVault.Pages
{
    public class LoginModel : PageModel
    {
        private readonly GamerVaultDbContext _db;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(GamerVaultDbContext db, ILogger<LoginModel> logger)
        {
            _db = db;
            _logger = logger;
        }

        [BindProperty]
        public LoginInputModel Input { get; set; }

        [TempData]
        public string LoginSuccessMessage { get; set; }

        public class LoginInputModel
        {
            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Enter a valid email.")]
            public string Email { get; set; }

            [Required(ErrorMessage = "Password is required.")]
            public string Password { get; set; }
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = _db.Users.FirstOrDefault(u => u.Email == Input.Email);
            if (user == null || !VerifyPassword(Input.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                _logger.LogWarning("Failed login attempt for email: {Email}", Input.Email);
                return Page();
            }

            // ✅ Build claims for the signed-in user
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // ✅ This enables Profile page logic
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTime.UtcNow.AddHours(12)
                });


            _logger.LogInformation("Login successful for user: {Email}", user.Email);

            TempData["LoginSuccessMessage"] = $"Welcome back, {user.Email}!";

            return RedirectToPage("/Index");
        }

        private bool VerifyPassword(string enteredPassword, string storedHash)
        {
            byte[] hashBytes = Convert.FromBase64String(storedHash);

            byte[] salt = new byte[128 / 8];
            Buffer.BlockCopy(hashBytes, 0, salt, 0, salt.Length);

            byte[] storedSubHash = new byte[hashBytes.Length - salt.Length];
            Buffer.BlockCopy(hashBytes, salt.Length, storedSubHash, 0, storedSubHash.Length);

            byte[] enteredHash = KeyDerivation.Pbkdf2(
                password: enteredPassword,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8);

            return storedSubHash.SequenceEqual(enteredHash);
        }
    }
}
