using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GamerVault.Data;
using GamerVault.Models;
using GamerVault.Utilities;

namespace GamerVault.Pages.Products
{
    public class ServicesModel : PageModel
    {
        private readonly GamerVaultDbContext _context;
        private readonly CartHelper _cartHelper;

        public ServicesModel(GamerVaultDbContext context, CartHelper cartHelper)
        {
            _context = context;
            _cartHelper = cartHelper;

        }

        public List<Product> Services { get; set; }

        public async Task OnGetAsync()
        {
            Services = await _context.Product
                .Where(p => p.Category == "Services") // Fetch only services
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