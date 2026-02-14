using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GamerVault.Data; // Ensure this namespace is correct
using GamerVault.Models; // Ensure this namespace is correct
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GamerVault.Pages
{
    public class IndexModel : PageModel
    {
        private readonly GamerVaultDbContext _context;

        public IndexModel(GamerVaultDbContext context)
        {
            _context = context;
        }

        public IList<Product> Products { get; set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Product != null)
            {
                Products = await _context.Product.ToListAsync();
            }
        }
    }
}
