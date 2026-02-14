using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace GamerVault.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
