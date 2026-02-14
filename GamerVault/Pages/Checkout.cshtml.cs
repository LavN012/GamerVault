using GamerVault.Data;
using GamerVault.Models;
using GamerVault.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GamerVault.Pages
{
    public class CheckoutModel : PageModel
    {
        private readonly GamerVaultDbContext _context;
        private readonly CartHelper _cartHelper;

        public CheckoutModel(GamerVaultDbContext context, CartHelper cartHelper)
        {
            _context = context;
            _cartHelper = cartHelper;
        }

        [BindProperty]
        public Order Order { get; set; }

        public List<CartHelper.CartItemViewModel> CartItems { get; set; }

        public void OnGet()
        {
            CartItems = _cartHelper.GetCart();
            Console.WriteLine("Cart Count: " + CartItems.Count);

            // Always ensure Order exists (prevents null reference)
            Order = new Order();

            // Only populate if user is signed in
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                Order.Username = User.Identity.Name;

                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    Order.UserId = userId;

                    // Load user details from DB
                    var user = _context.Users.FirstOrDefault(u => u.Id == userId);
                    if (user != null)
                    {
                        Order.CustomerName = user.FirstName + " " + user.LastName;
                        Order.CustomerEmail = user.Email;
                        Order.PhoneNumber = user.PhoneNumber;
                        Order.ShippingAddress = user.Address;
                    }
                }
            }
        }


        public async Task<IActionResult> OnPostAsync()
        {
            CartItems = _cartHelper.GetCart();

            if (!ModelState.IsValid || CartItems.Count == 0)
            {
                return Page(); // Show validation errors or empty cart
            }

            foreach (var key in HttpContext.Session.Keys)
            {
                Console.WriteLine($"Session Key: {key} | Value: {HttpContext.Session.GetString(key)}");
            }


            Order.Items = CartItems.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Price = item.Price,
                Quantity = item.Quantity
            }).ToList();

            // Attach logged-in user info (if available)
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                Order.Username = User.Identity.Name;

                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    Order.UserId = userId;
                }
            }

            // Save order
            _context.Orders.Add(Order);
            await _context.SaveChangesAsync();


            _cartHelper.ClearCart();

            return RedirectToPage("/OrderConfirmation", new { id = Order.Id });
        }
    }
}
