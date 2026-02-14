using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GamerVault.Data;
using GamerVault.Models;

namespace GamerVault.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly GamerVault.Data.GamerVaultDbContext _context;

        public IndexModel(GamerVault.Data.GamerVaultDbContext context)
        {
            _context = context;
        }

        public IList<Product> Product { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Product = await _context.Product.ToListAsync();
        }
    }
}
