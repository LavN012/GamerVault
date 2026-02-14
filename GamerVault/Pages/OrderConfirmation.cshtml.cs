using GamerVault.Data;
using GamerVault.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace GamerVault.Pages
{
    public class OrderConfirmationModel : PageModel
    {
        private readonly GamerVaultDbContext _context;

        public Order Order { get; set; }

        public OrderConfirmationModel(GamerVaultDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet(int id)
        {
            Order = _context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == id);

            if (Order == null)
            {
                return RedirectToPage("/Index"); // Redirect if order not found
            }

            return Page();
        }
    }
}
