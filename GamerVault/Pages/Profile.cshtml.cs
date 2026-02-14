using GamerVault.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Security.Claims;

namespace GamerVault.Pages
{
    [Authorize] // Required
    public class ProfileModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public ProfileModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public User CurrentUser { get; set; }

        public IActionResult OnGet()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return RedirectToPage("/Login");
            }

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                connection.Open();
                var command = new SqlCommand("SELECT Id, Email, FirstName, LastName, Address, PhoneNumber FROM Users WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", userId);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        CurrentUser = new User
                        {
                            Id = reader.GetInt32(0),
                            Email = reader.GetString(1),
                            FirstName = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            LastName = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Address = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            PhoneNumber = reader.IsDBNull(5) ? "" : reader.GetString(5)
                        };
                    }
                }
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return RedirectToPage("/Login");
            }

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                connection.Open();
                var command = new SqlCommand(
                    "UPDATE Users SET FirstName=@FirstName, LastName=@LastName, Address=@Address, PhoneNumber=@PhoneNumber WHERE Id=@Id",
                    connection);
                command.Parameters.AddWithValue("@FirstName", CurrentUser.FirstName ?? "");
                command.Parameters.AddWithValue("@LastName", CurrentUser.LastName ?? "");
                command.Parameters.AddWithValue("@Address", CurrentUser.Address ?? "");
                command.Parameters.AddWithValue("@PhoneNumber", CurrentUser.PhoneNumber ?? "");
                command.Parameters.AddWithValue("@Id", userId);

                command.ExecuteNonQuery();
            }

            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToPage();
        }
    }
}
