using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using GamerVault.Models;
using GamerVault.Utilities;
using GamerVault.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace GamerVault.Pages
{
    public class ConsolesModel : PageModel
    {
        private readonly GamerVaultDbContext _context;
        private readonly CartHelper _cartHelper;

        public List<Product> Consoles { get; set; }

        public ConsolesModel(GamerVaultDbContext context, CartHelper cartHelper)
        {
            _context = context;
            _cartHelper = cartHelper;
        }

        public async Task OnGetAsync()
        {
            Consoles = await _context.Product
                .Where(p => p.Category == "Console")
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(int productId)
        {
            var product = await _context.Product.FindAsync(productId);
            if (product == null)
                return RedirectToPage();

            var item = new CartHelper.CartItemViewModel
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.Price,
                Quantity = 1
            };

            _cartHelper.AddToCart(item.ProductId, item.ProductName, item.Price, item.Quantity);

            return RedirectToPage("/Cart");
        }
    }
}
