namespace GamerVault.Models
{
    public class PasswordResetToken
    {
        public int Id { get; set; }

        public int UserId { get; set; }   // link to User
        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool Used { get; set; }

        public User User { get; set; }    // navigation property
    }

}
