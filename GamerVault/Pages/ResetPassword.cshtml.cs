using GamerVault.Data;
using GamerVault.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace GamerVault.Pages
{
    public class ResetPasswordModel : PageModel
    {
        private readonly GamerVaultDbContext _db;

        public ResetPasswordModel(GamerVaultDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public string Token { get; set; }

        [BindProperty]
        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; }

        [BindProperty]
        [Required]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }

        public IActionResult OnGet(string email, string token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            Token = token;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            //var resetToken = await _db.PasswordResetTokens
            //    .FirstOrDefaultAsync(t =>
            //        t.Email == Email &&
            //        t.Token == Token &&
            //        t.ExpiresAt > DateTime.UtcNow);

            //if (resetToken == null)
            //{
            //    ModelState.AddModelError(string.Empty,
            //        "This password reset link is invalid or has expired.");
            //    return Page();
            //}

            //var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == Email);

            var resetToken = await _db.PasswordResetTokens
    .Include(t => t.User)
    .FirstOrDefaultAsync(t =>
        t.Token == Token &&
        !t.Used &&
        t.ExpiryDate > DateTime.UtcNow);

            if (resetToken == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid or expired reset token.");
                return Page();
            }

            var user = resetToken.User; // this is your user

            if (user == null)
            {
                // Security: do not reveal anything
                return RedirectToPage("/Login");
            }

            //user.PasswordHash = HashPassword(Password);

            //_db.PasswordResetTokens.Remove(resetToken);
            //await _db.SaveChangesAsync();

            user.PasswordHash = HashPassword(Password);
            resetToken.Used = true;

            await _db.SaveChangesAsync();


            TempData["PasswordResetSuccess"] = true;
            return RedirectToPage("/Login");
        }

        private static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);

            byte[] hash = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32);

            byte[] result = new byte[salt.Length + hash.Length];
            Buffer.BlockCopy(salt, 0, result, 0, salt.Length);
            Buffer.BlockCopy(hash, 0, result, salt.Length, hash.Length);

            return Convert.ToBase64String(result);
        }
    }
}
