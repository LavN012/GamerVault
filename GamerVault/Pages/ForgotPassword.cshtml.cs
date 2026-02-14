using GamerVault.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace GamerVault.Pages
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly GamerVaultDbContext _db;

        public ForgotPasswordModel(GamerVaultDbContext db)
        {
            _db = db;
        }

        /* ===============================
           STEP 1: EMAIL INPUT
        =============================== */

        [BindProperty]
        [Required, EmailAddress]
        public string Email { get; set; }

        /* ===============================
           MODAL STATE
        =============================== */

        public bool ShowResetModal { get; set; } = false;

        /* ===============================
           STEP 2: MODAL FIELDS
        =============================== */

        [BindProperty]
        public int ResetUserId { get; set; }

        [BindProperty]
        [Required, MinLength(6)]
        public string NewPassword { get; set; }

        [BindProperty]
        [Required, Compare(nameof(NewPassword))]
        public string ConfirmPassword { get; set; }

        /* ===============================
           FIRST POST — CHECK EMAIL
        =============================== */

        public async Task<IActionResult> OnPostAsync()
        {
            // Only validate Email here
            ModelState.Remove(nameof(NewPassword));
            ModelState.Remove(nameof(ConfirmPassword));

            if (!ModelState.IsValid)
                return Page();

            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == Email);

            if (user != null)
            {
                ResetUserId = user.Id;
                ShowResetModal = true;
            }

            // Security: same response whether user exists or not
            return Page();
        }

        /* ===============================
           SECOND POST — RESET PASSWORD
        =============================== */

        public async Task<IActionResult> OnPostResetAsync()
        {
            // Email is not needed here
            ModelState.Remove(nameof(Email));

            if (!ModelState.IsValid)
            {
                ShowResetModal = true;
                return Page();
            }

            var user = await _db.Users.FindAsync(ResetUserId);
            if (user == null)
                return RedirectToPage("/Login");

            user.PasswordHash = HashPassword(NewPassword);
            await _db.SaveChangesAsync();

            TempData["PasswordResetSuccess"] = true;
            return RedirectToPage("/Login");
        }

        /* ===============================
           PASSWORD HASHING
        =============================== */

        private static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            var hash = KeyDerivation.Pbkdf2(
                password,
                salt,
                KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32);

            var combined = new byte[salt.Length + hash.Length];
            Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
            Buffer.BlockCopy(hash, 0, combined, salt.Length, hash.Length);

            return Convert.ToBase64String(combined);
        }
    }
}
