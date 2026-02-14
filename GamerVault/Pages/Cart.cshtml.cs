using Microsoft.AspNetCore.Mvc.RazorPages;
using GamerVault.Utilities;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace GamerVault.Pages
{
    public class CartModel : PageModel
    {
        private readonly CartHelper _cartHelper;

        public List<CartHelper.CartItemViewModel> CartItems { get; set; } = new();

        public CartModel(CartHelper cartHelper)
        {
            _cartHelper = cartHelper;
        }

        public void OnGet()
        {
            // Load cart items from session
            CartItems = _cartHelper.GetCart();
        }

        public IActionResult OnPostRemove(int productId)
        {
            _cartHelper.RemoveFromCart(productId);
            return RedirectToPage();
        }

        public IActionResult OnPostUpdateQuantity(int productId, int quantity)
        {
            _cartHelper.UpdateQuantity(productId, quantity);
            return RedirectToPage();
        }


        public IActionResult OnPostClear()
        {
            _cartHelper.ClearCart();
            return RedirectToPage();
        }
    }
}
